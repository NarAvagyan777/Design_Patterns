using System;

public interface IPaymentServise {
    void MakePay (decimal amount);
    void Refund (decimal amount);
}

public class RealPayment : IPaymentServise {
        public void MakePay (decimal amount) {
        Console.WriteLine ($"Pay amount {amount}");
         }
         public void Refund (decimal amount) {
            Console.WriteLine ($"return {amount}");
         }
    } 
public class User {
    public string UserName { get; set; }
    public string Role { get; set; }

    public User (string userName, string role) {
        UserName = userName;
        Role = role;
    }
}


public class ProxyClass : IPaymentServise {
     private   RealPayment realPayment;
     private User user;

     public ProxyClass (User user) {
        this.user = user;
        realPayment = new RealPayment();
     }

     public void MakePay (decimal amount) {
        realPayment.MakePay (amount);
     }
     public void Refund (decimal amount) {
        if (user.Role == "admin") {
            realPayment.Refund (amount);
        }
        else {
            Console.WriteLine ("dont can");
        }
     }
}
class Program {
    static void Main (string[] args) {
        User user = new User ("Narek", "user");
        User user1= new User ("Karen", "admin");

        var example1 = new ProxyClass (user);
        var example2 = new ProxyClass (user1);

        example1.MakePay(100);
        example1.Refund(500);

        example2.MakePay(102);
        example2.Refund(00);
    }
}
