using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BeautyEshop.Models.Entities.Message
{
  public  class Message:BaseEntity
    {
        public long SenderUserId { get; set; }
        public long RecieverUserId { get; set; }
        public bool IsSeen { get; set; }
        public string MessageText { get; set; }
        public long ConversationId { get; set; }
        public virtual  Conversation Conversation { get; set; }

        [NotMapped]
        public string CreationDatewithHoutStr
        {
            get
            {
                System.Globalization.PersianCalendar pc = new System.Globalization.PersianCalendar();
                string year = pc.GetYear(CreationDate).ToString().PadLeft(4, '0');
                string month = pc.GetMonth(CreationDate).ToString().PadLeft(2, '0');
                string day = pc.GetDayOfMonth(CreationDate).ToString().PadLeft(2, '0');
                return String.Format("{0}/{1}/{2}", year, month, day)+" "+pc.GetHour(CreationDate)+":" + pc.GetMinute(CreationDate)+ ":" + pc.GetSecond(CreationDate);
            }
        }
    }
}
