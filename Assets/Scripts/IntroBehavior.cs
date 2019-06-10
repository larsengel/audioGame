using UnityEngine;

public class IntroBehavior : MonoBehaviour
{
    public GameObject intro;
    public GameObject startRoom;
    
    // Start is called before the first frame update
    void Start()
    {
        var conversationManager = GetComponent<ConversationManager>();
        conversationManager.playConversation(
            name,
            null,
            null,
            intro,
            intro.GetComponent<ConversationProperties>().skippable,
            (int i) =>
            {
                conversationManager.isInConversation = false;
                GetComponent<ObjectManager>().StartGame(startRoom);
            });
    }
}
