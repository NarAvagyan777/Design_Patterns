using System;

    public  interface IProcesPayment {
        void Pay (double amount);
    }
    class StripeProcessor : IProcesPayment {
        public void Pay (double amount) {
            if (amount < 0) {
                throw new ArgumentOutOfRangeException ("you dont have enough amount");
            }
            Console.WriteLine ($"Stripe pay amount");
        }
    }
    class PayPalProcessor : IProcesPayment {
         public void Pay (double amount) {
            if (amount < 0) {
                throw new ArgumentOutOfRangeException ("you dont have enough amount");
            }
            Console.WriteLine ($"Paypal pay amount");
        }
    }
    class CryptoWalletProcessor : IProcesPayment {
         public void Pay (double amount) {
            if (amount < 0) {
                throw new ArgumentOutOfRangeException ("you dont have enough amount");
            }
            Console.WriteLine ($"Crypto pay amount");
        }
    }
    public abstract class Payment {
        protected IProcesPayment procesPayment;
        public Payment (IProcesPayment procesPayment) {
            this.procesPayment = procesPayment;
        }
        public abstract void Pay (double amount);
    }
    class BasicPayment : Payment {
        public BasicPayment (IProcesPayment procesPayment) : base (procesPayment) { }

        public override void Pay (double amount) {
            Console.WriteLine ("Basic.... ");
            procesPayment.Pay (amount);
        }
    }
    
    class SubscriptionPayment : Payment {
        public SubscriptionPayment (IProcesPayment procesPayment) : base (procesPayment) { }

        public override void Pay (double amount) {
            Console.WriteLine ("Subscription...");
            procesPayment.Pay(amount);
        }
    }
    class Program {
        static void Main (string[] args) {
            IProcesPayment strip = new StripeProcessor();
            IProcesPayment paypal = new PayPalProcessor();
            IProcesPayment crypto =  new CryptoWalletProcessor();

            Payment payment1 = new BasicPayment(strip);
            payment1.Pay(100);
            Payment payment2 = new SubscriptionPayment(paypal);
            payment2.Pay(110);

        }
    }

 
