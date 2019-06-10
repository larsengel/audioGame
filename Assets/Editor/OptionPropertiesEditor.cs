using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(OptionProperties))]
public class OptionPropertiesEditor : Editor
{
    public override void OnInspectorGUI()
    {
        OptionProperties option = target as OptionProperties;

        if (option != null)
        {
            EditorGUILayout.LabelField("");
            EditorGUILayout.LabelField("------------ General Settings ------------");
            EditorGUILayout.PropertyField(serializedObject.FindProperty("objectName"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("type"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("isActive"), true);

            if (option.type == OptionTypesEnum.Room)
            {
                RoomGUI(option);
            }
            else if (option.type == OptionTypesEnum.Object)
            {
                ObjectGUI(option);
            } else if (option.type == OptionTypesEnum.Conditional)
            {
                EditorGUILayout.LabelField("");
                EditorGUILayout.LabelField("------------ Room Hierarchy ------------");
                EditorGUILayout.PropertyField(serializedObject.FindProperty("parent"), true);
                EditorGUILayout.LabelField("");
                EditorGUILayout.LabelField("------------ Conditional Children ------------");
                EditorGUILayout.PropertyField(serializedObject.FindProperty("conditionalChilds"), true);
            }
            else if (option.type == OptionTypesEnum.SwitchRoom)
            {
                ReadOptionGUI();
                ConversationGUI(option);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("leaveRoomSound"), true);
                //EditorGUILayout.PropertyField(serializedObject.FindProperty("roomTransition"), true);
                EditorGUILayout.LabelField("");
                EditorGUILayout.LabelField("------------ Switch Room ------------");
                EditorGUILayout.PropertyField(serializedObject.FindProperty("newRoom"), true);
                EditorGUILayout.LabelField("");
                EditorGUILayout.LabelField("------------ Interactions ------------");
                EditorGUILayout.PropertyField(serializedObject.FindProperty("isConditional"), new GUIContent("Conditional Child"), true);
                if (option.isConditional)
                {
                    EditorGUILayout.PropertyField(serializedObject.FindProperty("parent"), new GUIContent("Conditional Parent"), true);
                }
                EditorGUILayout.PropertyField(serializedObject.FindProperty("optionsToActivate"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("optionsToDeactivate"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("variablesToSet"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("variablesToUnset"), true);
                EditorGUILayout.PropertyField(serializedObject.FindProperty("leaveRoomConditions"), new GUIContent("Switch Room Conditions"), true);
            }
            else
            {
                base.OnInspectorGUI();
            }
        }
        serializedObject.ApplyModifiedProperties();
    }

    private void ReadOptionGUI()
    {
        EditorGUILayout.LabelField("");
        EditorGUILayout.LabelField("------------ Audio Settings ------------");
        EditorGUILayout.PropertyField(serializedObject.FindProperty("readOption"), new GUIContent("Read Option"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("readCurrentOption"), new GUIContent("Read Location"),  true);
    }

    private void RoomGUI(OptionProperties option)
    {
        EditorGUILayout.PropertyField(serializedObject.FindProperty("canLeaveRoom"), true);
        ReadOptionGUI();
        MusicAndAmbienceGUI(option);
        ConversationGUI(option);
        EditorGUILayout.LabelField("");
        EditorGUILayout.LabelField("------------ Interactions ------------");
        EditorGUILayout.PropertyField(serializedObject.FindProperty("isConditional"), new GUIContent("Conditional Child"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("optionsToActivate"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("optionsToDeactivate"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("variablesToSet"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("variablesToUnset"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("leaveRoomConditions"), true);
        EditorGUILayout.LabelField("");
        EditorGUILayout.LabelField("------------ Room Hierarchy ------------");
        EditorGUILayout.PropertyField(serializedObject.FindProperty("parent"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("children"), true);
       
    }

    private void ObjectGUI(OptionProperties option)
    {
        ReadOptionGUI();
        ConversationGUI(option);
        EditorGUILayout.LabelField("");
        EditorGUILayout.LabelField("------------ Interactions ------------");
        EditorGUILayout.PropertyField(serializedObject.FindProperty("isConditional"), new GUIContent("Conditional Child"), true);
        if (option.isConditional)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("parent"), new GUIContent("Conditional Parent"), true);
        }
        EditorGUILayout.PropertyField(serializedObject.FindProperty("optionsToActivate"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("optionsToDeactivate"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("variablesToSet"), true);
        EditorGUILayout.PropertyField(serializedObject.FindProperty("variablesToUnset"), true);

    }

    private void MusicAndAmbienceGUI(OptionProperties option)
    {
        EditorGUILayout.PropertyField(serializedObject.FindProperty("keepParentMusic"), true);
        if (!option.keepParentMusic)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("music"), true);
            if (option.music != null)
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("musicVolume"), true);
            }
            //EditorGUILayout.PropertyField(serializedObject.FindProperty("roomTransition"), true);
        }
        EditorGUILayout.PropertyField(serializedObject.FindProperty("keepParentAmbience"), true);
        if (!option.keepParentAmbience)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("ambienceSound"), true);
        }
        EditorGUILayout.PropertyField(serializedObject.FindProperty("leaveRoomSound"), true);
    }

    private void ConversationGUI(OptionProperties option)
    {
        if (option.conversationObject == null)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("isConversationSkippable"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("singleConversation"), true);
            EditorGUILayout.PropertyField(serializedObject.FindProperty("singleConversationSecondVisit"), true);
        }

        if (option.singleConversation == null)
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("conversationObject"), true);
        }
    }
}


