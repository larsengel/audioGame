
public class ReadLocationBehavior : AbstractSingleTapBehavior {
    protected override void Execute() {
        var currentObject = objectManager.currentObject;
        var optionProperties = currentObject.GetComponent<OptionProperties>();
        
        conversationManager.playConversation(
            optionProperties.name,
            optionProperties.readCurrentOption,
            null,
            null, 
            false,
            (int i) =>
            {
                conversationManager.isInConversation = false;
                scrollIndicationSource.PlaySound();
            });
    }

}
 