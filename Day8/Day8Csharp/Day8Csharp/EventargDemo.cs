using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day8Csharp
{
    // 1.Create a custom Event Arguments
    public class ButtonClickEvenetArgs :EventArgs
    {
        public string ClickBy { get; } //readonly property

        public ButtonClickEvenetArgs(string ClickBy)
        {
            this.ClickBy = ClickBy;
        }
    }

    public class Button
    {
        // create an event
        public event EventHandler<ButtonClickEvenetArgs> ButtonClicked;

        public void Click(string user)
        {
            // Console.WriteLine($"{user} clicked the button");
            Console.WriteLine("Event Raised");
            OnButtonClicked(new ButtonClickEvenetArgs(user));
        }

        protected virtual void OnButtonClicked(ButtonClickEvenetArgs e)
        {
            ButtonClicked.Invoke(this, e);
        }
    }
    class EventargDemo
    {
        public static void Button_ButtonClicked(object sender,ButtonClickEvenetArgs e)
        {
            Console.WriteLine($"Button was clicked by {e.ClickBy}");
        }

        public static void Main()
        {
            Button button = new Button();

            // subscribe to the event

            button.ButtonClicked += Button_ButtonClicked;

            button.Click("Bob");
            button.Click("Hari");

            Console.ReadLine();
        }
    }
}
