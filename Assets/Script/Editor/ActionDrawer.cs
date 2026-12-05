using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(Action))]
public sealed class ActionDrawer : PropertyDrawer
{
    private const float FieldSpacing = 6f;
    private const float TimePrecision = 100f;

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        float lineHeight = EditorGUIUtility.singleLineHeight;
        if (!property.isExpanded)
        {
            return lineHeight;
        }

        return lineHeight * 6f + EditorGUIUtility.standardVerticalSpacing * 5f;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;
        Rect row = new Rect(position.x, position.y, position.width, lineHeight);
        property.isExpanded = EditorGUI.Foldout(row, property.isExpanded, label, true);

        if (property.isExpanded)
        {
            SerializedProperty launchTimeProperty = property.FindPropertyRelative("timeToShot");
            SerializedProperty arrivalTimeProperty = property.FindPropertyRelative("arrivalTime");

            float y = position.y + lineHeight + spacing;
            float fieldWidth = (position.width - FieldSpacing) * 0.5f;
            Rect launchRect = new Rect(position.x, y, fieldWidth, lineHeight);
            Rect arrivalRect = new Rect(position.x + fieldWidth + FieldSpacing, y, fieldWidth, lineHeight);

            float launchTime = EditorGUI.DelayedFloatField(
                launchRect,
                new GUIContent("Min lancio"),
                launchTimeProperty.floatValue);
            launchTime = RoundToTwoDecimalPlaces(Mathf.Clamp(
                launchTime,
                0f,
                Action.MaxTimelineTime - Action.MinTravelDuration));

            float arrivalTime = EditorGUI.DelayedFloatField(
                arrivalRect,
                new GUIContent("Max arrivo"),
                arrivalTimeProperty.floatValue);
            arrivalTime = RoundToTwoDecimalPlaces(Mathf.Clamp(
                arrivalTime,
                launchTime + Action.MinTravelDuration,
                Action.MaxTimelineTime));

            launchTimeProperty.floatValue = launchTime;
            arrivalTimeProperty.floatValue = arrivalTime;

            y += lineHeight + spacing;
            row = new Rect(position.x, y, position.width, lineHeight);
            Rect sliderRect = EditorGUI.PrefixLabel(row, new GUIContent("Intervallo"));
            EditorGUI.MinMaxSlider(
                sliderRect,
                ref launchTime,
                ref arrivalTime,
                0f,
                Action.MaxTimelineTime);

            launchTime = RoundToTwoDecimalPlaces(Mathf.Clamp(
                launchTime,
                0f,
                Action.MaxTimelineTime - Action.MinTravelDuration));
            arrivalTime = RoundToTwoDecimalPlaces(Mathf.Clamp(
                arrivalTime,
                launchTime + Action.MinTravelDuration,
                Action.MaxTimelineTime));
            launchTimeProperty.floatValue = launchTime;
            arrivalTimeProperty.floatValue = arrivalTime;

            y += lineHeight + spacing;
            row = new Rect(position.x, y, position.width, lineHeight);
            EditorGUI.LabelField(
                row,
                "Durata volo",
                $"{arrivalTimeProperty.floatValue - launchTimeProperty.floatValue:0.00} s");

            y += lineHeight + spacing;
            row = new Rect(position.x, y, position.width, lineHeight);
            EditorGUI.PropertyField(row, property.FindPropertyRelative("projectileType"));

            y += lineHeight + spacing;
            row = new Rect(position.x, y, position.width, lineHeight);
            EditorGUI.PropertyField(row, property.FindPropertyRelative("railIndex"));
        }

        EditorGUI.EndProperty();
    }

    private static float RoundToTwoDecimalPlaces(float value)
    {
        return Mathf.Round(value * TimePrecision) / TimePrecision;
    }
}
