namespace OOP_5_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01

            //ICircle circle= new Circle {Radius =10 };
            //circle.DisplayShapeInfo();  
            //IRectangle rectangle= new Rectangle { Height=5,Width=15};
            //rectangle.DisplayShapeInfo();


            #endregion

            #region Question 02


            //IAuthenticationService authService = new BasicAuthenticationService();

            //string userName = "user number 1", password = "pwd", rule = "Admin";

            //if (authService.AuthenticateUser(userName, password))
            //{
            //    Console.WriteLine($"User {userName} is Authenticated ");
            //}
            //else
            //{
            //    Console.WriteLine($"User {userName} not Authenticated ");
            //}

            //if (authService.AuthorizeUser(userName, rule))
            //{
            //    Console.WriteLine($"User {userName} Autherized ");
            //}
            //else
            //{
            //    Console.WriteLine($"User {userName} not Autherized ");
            //}



            #endregion


            #region Question 03
            
              INotificationService email = new EmailNotificationService();
              INotificationService push = new PushNotificationService();
            INotificationService sms = new SmsNotificationService();


            email.SendNotification("khaled@gmail.com", "msg sending sucsses");
              sms.SendNotification("23456789101","sms sending sucsses");
              push.SendNotification("pushed","pushed succes");

            #endregion


        }
    }
}
