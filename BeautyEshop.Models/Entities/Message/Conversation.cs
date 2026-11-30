using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Message
{
   public class Conversation:BaseEntity
    {
        public Conversation()
        {
            Messages = new List<Message>();
        }
        public long FirstUserId { get; set; }
        public long SecondUserId { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
    }
}
