using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(EnemyAttack))]
public sealed class EnemyAttackEditor : Editor
{
    private static readonly string[] BaseProjectileTypeNames = { "DODGE", "PARRY", "BAIT" };

    private const float TimePrecision = 100f;
    private const float RailLabelWidth = 58f;
    private const float HeaderHeight = 24f;
    private const float RailHeight = 34f;
    private const float NoteHeight = 22f;
    private const float ResizeHandleWidth = 8f;
    private const float MinZoom = 1f;
    private const float MaxZoom = 8f;

    private int selectedActionIndex = -1;
    private float zoom = MinZoom;
    private float viewStartTime;
    private bool draggingNote;
    private bool resizingNote;
    private bool resizingStart;
    private int dragControlId;
    private float dragStartMouseX;
    private float dragStartTime;
    private float dragStartArrival;

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty projectileData = serializedObject.FindProperty("projectileData");
        SerializedProperty railFactory = serializedObject.FindProperty("enemyRailFactoryPrefab");
        SerializedProperty actions = serializedObject.FindProperty("actions");

        EditorGUILayout.PropertyField(projectileData);
        EditorGUILayout.PropertyField(railFactory);
        EditorGUILayout.Space();

        int railCount = GetRailCount(actions, railFactory);
        DrawTimeline(actions, railFactory, railCount);
        DrawActionControls(actions, railCount);

        serializedObject.ApplyModifiedProperties();
    }

    private void DrawTimeline(SerializedProperty actions, SerializedProperty railFactory, int railCount)
    {
        EditorGUILayout.LabelField("Timeline attacco", EditorStyles.boldLabel);
        DrawZoomControls();

        Rect bounds = EditorGUILayout.GetControlRect(
            false,
            HeaderHeight + railCount * RailHeight);
        EditorGUI.DrawRect(bounds, new Color(0.13f, 0.13f, 0.13f));

        Rect grid = new Rect(
            bounds.x + RailLabelWidth,
            bounds.y + HeaderHeight,
            Mathf.Max(1f, bounds.width - RailLabelWidth - 8f),
            railCount * RailHeight);

        HandleZoomInput(grid);
        DrawGrid(bounds, grid, railCount);

        int controlId = GUIUtility.GetControlID(FocusType.Passive);
        for (int i = 0; i < actions.arraySize; i++)
        {
            SerializedProperty action = actions.GetArrayElementAtIndex(i);
            SerializedProperty launch = action.FindPropertyRelative("timeToShot");
            SerializedProperty arrival = action.FindPropertyRelative("arrivalTime");
            SerializedProperty rail = action.FindPropertyRelative("railIndex");
            SerializedProperty type = action.FindPropertyRelative("projectileType");
            int effectiveType = GetEffectiveTypeIndex(actions, i, type.enumValueIndex);

            int actionRail = rail.intValue;
            int displayRail = Mathf.Clamp(actionRail, 0, railCount - 1);
            float y = grid.y + displayRail * RailHeight + (RailHeight - NoteHeight) * 0.5f;
            float startX = TimeToX(grid, launch.floatValue);
            float endX = TimeToX(grid, arrival.floatValue);
            if (endX < grid.x || startX > grid.xMax)
            {
                continue;
            }

            float visibleStartX = Mathf.Max(grid.x, startX);
            float visibleEndX = Mathf.Min(grid.xMax, endX);
            Rect noteRect = new Rect(
                visibleStartX,
                y,
                Mathf.Max(1f, visibleEndX - visibleStartX),
                NoteHeight);
            bool selected = i == selectedActionIndex;
            bool invalidRail = actionRail < 0 || actionRail >= railCount;

            Color noteColor = GetActionColor(effectiveType);
            if (invalidRail)
            {
                noteColor = new Color(0.9f, 0.2f, 0.2f);
            }

            if (selected)
            {
                EditorGUI.DrawRect(Expand(noteRect, 2f), Color.white);
            }
            EditorGUI.DrawRect(noteRect, noteColor);
            EditorGUI.DrawRect(
                new Rect(noteRect.xMax - 2f, noteRect.y + 2f, 2f, noteRect.height - 4f),
                new Color(1f, 1f, 1f, 0.9f));

            string typeLabel = GetActionTypeLabel(effectiveType);
            GUI.Label(
                noteRect,
                new GUIContent(
                    $"{typeLabel}  {arrival.floatValue:0.00}s",
                    $"Tipo {GetActionTypeName(effectiveType)}, lancio {launch.floatValue:0.00}s, arrivo {arrival.floatValue:0.00}s, rail {actionRail}"));

            HandleNoteInput(
                actions,
                i,
                noteRect,
                grid,
                railCount,
                controlId,
                launch.floatValue,
                arrival.floatValue,
                actionRail,
                startX >= grid.x && startX <= grid.xMax,
                endX >= grid.x && endX <= grid.xMax);
        }

        HandleNoteDrag(actions, grid, railCount, controlId);
        Rect scrollbar = EditorGUILayout.GetControlRect(false, EditorGUIUtility.singleLineHeight);
        viewStartTime = GUI.HorizontalScrollbar(
            scrollbar,
            viewStartTime,
            GetViewDuration(),
            0f,
            Action.MaxTimelineTime);
        viewStartTime = Mathf.Clamp(
            viewStartTime,
            0f,
            Action.MaxTimelineTime - GetViewDuration());
    }

    private void DrawZoomControls()
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.LabelField("Zoom", GUILayout.Width(38f));
            float newZoom = EditorGUILayout.Slider(zoom, MinZoom, MaxZoom);
            if (!Mathf.Approximately(newZoom, zoom))
            {
                SetZoom(newZoom, viewStartTime + GetViewDuration() * 0.5f, 0.5f);
            }

            EditorGUILayout.LabelField($"{zoom:0.0}x", GUILayout.Width(36f));
            if (GUILayout.Button("Adatta", GUILayout.Width(54f)))
            {
                zoom = MinZoom;
                viewStartTime = 0f;
            }
        }
    }

    private void HandleZoomInput(Rect grid)
    {
        Event currentEvent = Event.current;
        if (currentEvent.type != EventType.ScrollWheel || !grid.Contains(currentEvent.mousePosition))
        {
            return;
        }

        float anchor = Mathf.Clamp01((currentEvent.mousePosition.x - grid.x) / grid.width);
        float anchorTime = viewStartTime + anchor * GetViewDuration();
        float zoomFactor = currentEvent.delta.y > 0f ? 0.8f : 1.25f;
        SetZoom(zoom * zoomFactor, anchorTime, anchor);
        currentEvent.Use();
        Repaint();
    }

    private void SetZoom(float newZoom, float anchorTime, float anchor)
    {
        zoom = Mathf.Clamp(newZoom, MinZoom, MaxZoom);
        float duration = GetViewDuration();
        viewStartTime = Mathf.Clamp(
            anchorTime - anchor * duration,
            0f,
            Action.MaxTimelineTime - duration);
    }

    private float GetViewDuration()
    {
        return Action.MaxTimelineTime / zoom;
    }

    private void DrawGrid(Rect bounds, Rect grid, int railCount)
    {
        for (int rail = 0; rail < railCount; rail++)
        {
            Rect lane = new Rect(grid.x, grid.y + rail * RailHeight, grid.width, RailHeight);
            Color laneColor = rail % 2 == 0
                ? new Color(0.18f, 0.18f, 0.18f)
                : new Color(0.16f, 0.16f, 0.16f);
            EditorGUI.DrawRect(lane, laneColor);
            GUI.Label(
                new Rect(bounds.x + 4f, lane.y, RailLabelWidth - 8f, RailHeight),
                $"Rail {rail}",
                EditorStyles.miniLabel);
        }

        int firstHalfSecond = Mathf.CeilToInt(viewStartTime * 2f);
        int lastHalfSecond = Mathf.FloorToInt((viewStartTime + GetViewDuration()) * 2f);
        for (int halfSecond = firstHalfSecond; halfSecond <= lastHalfSecond; halfSecond++)
        {
            float time = halfSecond * 0.5f;
            float x = TimeToX(grid, time);
            bool major = halfSecond % 2 == 0;
            Color lineColor = major
                ? new Color(0.4f, 0.4f, 0.4f)
                : new Color(0.27f, 0.27f, 0.27f);
            EditorGUI.DrawRect(
                new Rect(x, grid.y, major ? 1.5f : 1f, grid.height),
                lineColor);

            if (major)
            {
                GUI.Label(
                    new Rect(x - 12f, bounds.y, 30f, HeaderHeight),
                    $"{time:0}s",
                    EditorStyles.miniLabel);
            }
        }
    }

    private void HandleNoteInput(
        SerializedProperty actions,
        int actionIndex,
        Rect noteRect,
        Rect grid,
        int railCount,
        int controlId,
        float launchTime,
        float arrivalTime,
        int railIndex,
        bool launchVisible,
        bool arrivalVisible)
    {
        Event currentEvent = Event.current;
        if (currentEvent.type != EventType.MouseDown ||
            currentEvent.button != 0 ||
            !noteRect.Contains(currentEvent.mousePosition))
        {
            return;
        }

        selectedActionIndex = actionIndex;
        draggingNote = true;
        resizingNote = arrivalVisible &&
                        Mathf.Abs(currentEvent.mousePosition.x - noteRect.xMax) <= ResizeHandleWidth;
        resizingStart = !resizingNote && launchVisible &&
                        Mathf.Abs(currentEvent.mousePosition.x - noteRect.xMin) <= ResizeHandleWidth;
        dragControlId = controlId;
        dragStartMouseX = currentEvent.mousePosition.x;
        dragStartTime = launchTime;
        dragStartArrival = arrivalTime;
        GUIUtility.hotControl = controlId;
        GUIUtility.keyboardControl = 0;
        currentEvent.Use();
        Repaint();
    }

    private void HandleNoteDrag(SerializedProperty actions, Rect grid, int railCount, int controlId)
    {
        Event currentEvent = Event.current;
        if (!draggingNote || dragControlId != controlId || GUIUtility.hotControl != controlId)
        {
            return;
        }

        if (currentEvent.type == EventType.MouseDrag)
        {
            if (selectedActionIndex >= 0 && selectedActionIndex < actions.arraySize)
            {
                SerializedProperty action = actions.GetArrayElementAtIndex(selectedActionIndex);
                float deltaTime = (currentEvent.mousePosition.x - dragStartMouseX) /
                                  (grid.width / GetViewDuration());
                float launch = dragStartTime;
                float arrival = dragStartArrival;

                if (resizingNote)
                {
                    arrival += deltaTime;
                }
                else if (resizingStart)
                {
                    launch = Mathf.Clamp(
                        dragStartTime + deltaTime,
                        0f,
                        dragStartArrival - Action.MinTravelDuration);
                }
                else
                {
                    float duration = dragStartArrival - dragStartTime;
                    launch = Mathf.Clamp(
                        dragStartTime + deltaTime,
                        0f,
                        Action.MaxTimelineTime - duration);
                    arrival = launch + duration;
                }

                SetActionTimes(action, launch, arrival);

                int rail = Mathf.FloorToInt(
                    (currentEvent.mousePosition.y - grid.y) / RailHeight);
                action.FindPropertyRelative("railIndex").intValue =
                    Mathf.Clamp(rail, 0, railCount - 1);
            }

            GUI.changed = true;
            currentEvent.Use();
            Repaint();
        }
        else if (currentEvent.type == EventType.MouseUp)
        {
            draggingNote = false;
            resizingNote = false;
            resizingStart = false;
            GUIUtility.hotControl = 0;
            currentEvent.Use();
        }
    }

    private void DrawActionControls(SerializedProperty actions, int railCount)
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Aggiungi action"))
            {
                actions.InsertArrayElementAtIndex(actions.arraySize);
                selectedActionIndex = actions.arraySize - 1;
                SerializedProperty addedAction = actions.GetArrayElementAtIndex(selectedActionIndex);
                addedAction.FindPropertyRelative("timeToShot").floatValue = 0f;
                addedAction.FindPropertyRelative("arrivalTime").floatValue = Action.MinTravelDuration;
                addedAction.FindPropertyRelative("projectileType").enumValueIndex = 0;
                addedAction.FindPropertyRelative("railIndex").intValue = 0;
            }

            using (new EditorGUI.DisabledScope(
                       selectedActionIndex < 0 || selectedActionIndex >= actions.arraySize))
            {
                if (GUILayout.Button("Rimuovi selezionata"))
                {
                    actions.DeleteArrayElementAtIndex(selectedActionIndex);
                    selectedActionIndex = -1;
                }
            }
        }

        if (selectedActionIndex < 0 || selectedActionIndex >= actions.arraySize)
        {
            EditorGUILayout.HelpBox("Seleziona una nota nella timeline per modificarla.", MessageType.Info);
            return;
        }

        SerializedProperty action = actions.GetArrayElementAtIndex(selectedActionIndex);
        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"Action {selectedActionIndex + 1}", EditorStyles.boldLabel);

        SerializedProperty launchProperty = action.FindPropertyRelative("timeToShot");
        SerializedProperty arrivalProperty = action.FindPropertyRelative("arrivalTime");
        float launch = EditorGUILayout.DelayedFloatField("Lancio (s)", launchProperty.floatValue);
        float arrival = EditorGUILayout.DelayedFloatField("Arrivo (s)", arrivalProperty.floatValue);
        SetActionTimes(action, launch, arrival);

        SerializedProperty typeProperty = action.FindPropertyRelative("projectileType");
        int baseTypeIndex = typeProperty.enumValueIndex;
        if (baseTypeIndex < 0 || baseTypeIndex >= BaseProjectileTypeNames.Length)
        {
            baseTypeIndex = -1;
            EditorGUILayout.HelpBox(
                "CROSS è un tipo effettivo automatico. Seleziona un tipo base.",
                MessageType.Warning);
        }

        EditorGUI.BeginChangeCheck();
        int selectedBaseType = EditorGUILayout.Popup(
            "Tipo base",
            baseTypeIndex,
            BaseProjectileTypeNames);
        if (EditorGUI.EndChangeCheck() && selectedBaseType >= 0)
        {
            typeProperty.enumValueIndex = selectedBaseType;
        }

        int effectiveType = GetEffectiveTypeIndex(
            actions,
            selectedActionIndex,
            typeProperty.enumValueIndex);
        if (effectiveType != typeProperty.enumValueIndex)
        {
            EditorGUILayout.LabelField("Tipo effettivo", GetActionTypeName(effectiveType));
        }

        EditorGUILayout.IntSlider(
            action.FindPropertyRelative("railIndex"),
            0,
            Mathf.Max(0, railCount - 1),
            new GUIContent("Rail"));
    }

    private int GetRailCount(SerializedProperty actions, SerializedProperty railFactory)
    {
        EnemyRailFactory factory = railFactory.objectReferenceValue as EnemyRailFactory;
        if (factory != null)
        {
            SerializedObject factoryObject = new SerializedObject(factory);
            SerializedProperty settings = factoryObject.FindProperty("railSettings");
            if (settings != null && settings.isArray && settings.arraySize > 0)
            {
                return settings.arraySize;
            }
        }

        int count = 4;
        for (int i = 0; i < actions.arraySize; i++)
        {
            count = Mathf.Max(
                count,
                actions.GetArrayElementAtIndex(i).FindPropertyRelative("railIndex").intValue + 1);
        }

        return count;
    }

    private static void SetActionTimes(SerializedProperty action, float launch, float arrival)
    {
        launch = RoundToTwoDecimalPlaces(
            Mathf.Clamp(launch, 0f, Action.MaxTimelineTime - Action.MinTravelDuration));
        arrival = RoundToTwoDecimalPlaces(
            Mathf.Clamp(arrival, launch + Action.MinTravelDuration, Action.MaxTimelineTime));

        action.FindPropertyRelative("timeToShot").floatValue = launch;
        action.FindPropertyRelative("arrivalTime").floatValue = arrival;
    }

    private float TimeToX(Rect grid, float time)
    {
        return grid.x + ((time - viewStartTime) / GetViewDuration()) * grid.width;
    }

    private static Rect Expand(Rect rect, float amount)
    {
        return new Rect(
            rect.x - amount,
            rect.y - amount,
            rect.width + amount * 2f,
            rect.height + amount * 2f);
    }

    private static Color GetActionColor(int type)
    {
        switch (type)
        {
            case 0:
                return new Color(0.2f, 0.58f, 0.95f);
            case 1:
                return new Color(0.95f, 0.34f, 0.22f);
            case 3:
                return new Color(0.75f, 0.42f, 0.92f);
            default:
                return new Color(0.55f, 0.58f, 0.62f);
        }
    }

    private static int GetEffectiveTypeIndex(
        SerializedProperty actions,
        int actionIndex,
        int configuredType)
    {
        List<KeyValuePair<int, float>> orderedArrivals = new List<KeyValuePair<int, float>>();
        for (int i = 0; i < actions.arraySize; i++)
        {
            int otherConfiguredType = actions
                .GetArrayElementAtIndex(i)
                .FindPropertyRelative("projectileType")
                .enumValueIndex;
            if (otherConfiguredType != 0 && otherConfiguredType != 1)
            {
                continue;
            }

            float otherArrival = actions
                .GetArrayElementAtIndex(i)
                .FindPropertyRelative("arrivalTime")
                .floatValue;
            orderedArrivals.Add(new KeyValuePair<int, float>(i, otherArrival));
        }

        orderedArrivals.Sort((left, right) => left.Value.CompareTo(right.Value));
        int groupStart = 0;
        while (groupStart < orderedArrivals.Count)
        {
            int groupEnd = groupStart + 1;
            while (groupEnd < orderedArrivals.Count &&
                   orderedArrivals[groupEnd].Value - orderedArrivals[groupStart].Value <= EnemyAttack.CrossArrivalTolerance)
            {
                groupEnd++;
            }

            if (groupEnd - groupStart > 1)
            {
                for (int i = groupStart; i < groupEnd; i++)
                {
                    if (orderedArrivals[i].Key == actionIndex)
                    {
                        return 3;
                    }
                }
            }

            groupStart = groupEnd;
        }

        return configuredType;
    }

    private static string GetActionTypeLabel(int type)
    {
        switch (type)
        {
            case 0:
                return "D";
            case 1:
                return "P";
            case 3:
                return "X";
            default:
                return "N";
        }
    }

    private static string GetActionTypeName(int type)
    {
        switch (type)
        {
            case 0:
                return "Dodge";
            case 1:
                return "Perry";
            case 3:
                return "Cross";
            default:
                return "None";
        }
    }

    private static float RoundToTwoDecimalPlaces(float value)
    {
        return Mathf.Round(value * TimePrecision) / TimePrecision;
    }
}
