using System.Collections.Generic;

namespace ClassLibrary
{
    public class ViewModelMessage
    {
        public List<string> Message { get; set; }
        public ViewModelMessage(List<string> Message) {
            this.Message = Message;
        }
    }
}