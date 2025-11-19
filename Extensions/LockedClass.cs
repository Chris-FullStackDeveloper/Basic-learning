namespace Extensions
{
    // sealed impedisce che la classe possa essere ereditata da altre classi.
    public sealed class LockedClass
    {
        public string GetMessage()
        {
            return "This is a message...";
        }
    }
}
