namespace Exceptions
{
    public class InvalidPersonIDExample : ArgumentException
    {
        public InvalidPersonIDExample() : base()
        {
            
        }
        public InvalidPersonIDExample(string? message) : base(message)
        {

        }
        public InvalidPersonIDExample(string? message, Exception? innerException)
        {
            
        }
    }
}
