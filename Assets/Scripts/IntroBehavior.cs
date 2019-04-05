using UnityEngine;

public class IntroBehavior : MonoBehaviour
{
    public GameObject intro;
    public GameObject startRoom;
    
    // Start is called before the first frame update
    void Start()
    {
        ConversationManager conversationManager = GetComponent<ConversationManager>();
        conversationManager.playConversation(
            name,
            null,
            null,
            intro,
            (int i) =>
            {
                conversationManager.isInConversation = false;
                GetComponent<ObjectManager>().StartGame(startRoom);
            });
    }
}
