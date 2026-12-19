namespace Task_2
{
    internal class Book
    {

        /*
            
            Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a variable of type object. Print it.
         
         */
        public string Title;
        public int Pages;
        public override string ToString()
        {
            return $"Title: {Title}, Pages: {Pages}";
        }
        
    }
}
