namespace Employee_Management_System.Exceptions
{
    public class BadRequestException : Exception
    {
        public BadRequestException(string message ) : base(message) 
        {
            
        }
    }

}
