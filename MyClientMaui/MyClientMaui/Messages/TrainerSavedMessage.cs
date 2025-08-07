using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyClientMaui.Messages
{
    public class TrainerSavedMessage : ValueChangedMessage<bool>
    {
        public TrainerSavedMessage(bool value) : base(value)
        {
        }
    }
}
