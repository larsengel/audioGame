/*
using UnityEditor;

[CustomEditor(typeof(ConversationProperties))]
public class ConversationPropertiesEditor : Editor
{
    // Start is called before the first frame update
    public override void OnInspectorGUI()
    {
        ConversationProperties option = target as ConversationProperties;

        if (option != null)
        {
            EditorGUILayout.LabelField("");
            EditorGUILayout.PropertyField(serializedObject.FindProperty("type"), true);
            
            switch (option.type)
            {
                case ConversationTypesEnum.Standard:
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("audioClips"), true);
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("clipsSecondVisit"), true);
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("conditionalConversations"), true);
                    break;
                case ConversationTypesEnum.Conditional:
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("conditionalConversations"), true);
                    break;
                case ConversationTypesEnum.Triggered:
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("triggeredConversation"), true);
                    break;
            }
        }
        serializedObject.ApplyModifiedProperties();
    }
}
*/
