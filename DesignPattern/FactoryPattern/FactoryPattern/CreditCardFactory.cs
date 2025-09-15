using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactoryPattern.Implementors;

namespace FactoryPattern
{
    public class CreditCardFactory
    {
        public static ICreditCard GetCreditCard(string cardType)
        {
            

            ICreditCard cardDetails=null;

            // based on the card type we will create appropriate objects

            if (cardType == "MoneyBack")
            {
                //cardDetails=new Implementors.MoneyBack

                cardDetails = new MoneyBack();

            }
            else if (cardType == "Platinum")
            {
                cardDetails = new Platinum();
            }

            else if (cardType == "Titanium")
            {
                cardDetails = new Titanium();
            }
            else
            {
                Console.WriteLine("invalid");
            }

            return cardDetails;

        }
    }
}
