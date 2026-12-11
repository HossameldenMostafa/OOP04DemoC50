using Demo.AbstractClasses;
using Demo.DefaultInterfaceMethod;
using Demo.ExplicitImplementation;
using Demo.MultipleIOImplementaion;
using Demo.PaymentSystem;
using Demo.SimpleInterface;

namespace Demo
{
    internal class Program
    {
        public static void PrintShapeInfo(IShape shape)
        {
            if (shape == null) return;

            Console.WriteLine($"{shape.GetType().Name} , Area = {shape.Area()} , Perimeter = {shape.Perimeter}");
        }
        static void Main(string[] args)
        {
            #region Simple Interface

            #region Example 01

            // You Cannot Take Object From Interface
            //IPrintable IP = new IPrintable(); Wrong

            //Report Rep = new Report("C#", DateTime.Now);
            //Rep.PrintInfo();

            //Invoice Inv = new Invoice(102011, 5000);
            //Inv.PrintInfo();

            //IPrintable Ip = new Report("SQL" , DateTime.Now);
            //Ip.PrintInfo();
            #endregion

            #region Example 02

            //Circle C1 = new Circle(5);
            //Rectangle R1 = new Rectangle(4, 6);

            //Console.WriteLine($"---- Circle : {C1} ----");
            //Console.WriteLine($"Area of Circle = {C1.Area()}");
            //Console.WriteLine($"Perimeter o Circle = {C1.Perimeter()}");
            //C1.Draw();
            //Console.WriteLine();
            //Console.WriteLine();
            //Console.WriteLine($"---- Rectangle : {R1} ----");
            //Console.WriteLine($"Area of Rectangle = {R1.Area()}");
            //Console.WriteLine($"Perimeter of Rectangle = {R1.Perimeter()}");
            //R1.Draw();




            #endregion

            #endregion

            #region Interface PolyMorphism

            //IShape S1 = new Circle(5);
            //IShape S2 = new Rectangle(4, 6);
            // Reference From The [IO==Interface] Can Reer to Object Implement This IO

            //IShape[] Shapes = new IShape[]
            //{
            //    new Rectangle(5 , 6),
            //    new Circle(6),
            //    new Rectangle(8 , 10),
            //    new Circle(15)
            //};

            //foreach(IShape shape in Shapes)
            //{
            //    PrintShapeInfo(shape);
            //}


            #endregion

            #region Multiple Interface Implementation

            //SmartPhone phone = new SmartPhone("IPhone 17 Pro Max");

            //Console.WriteLine($"Phone Type : {phone.Model}");

            //phone.Call("010203045");
            //phone.SendSMS("Hello From Smart Phone");

            //phone.TakePhoto();
            //phone.RecordVideo();

            //phone.PlayMusic("Angham");
            //phone.PlayVideo("Doomsday");

            #endregion

            #region Explicit Implementation

            //Document Doc = new Document("Report.pdf");

            //((ILocalStorage)Doc).Save();
            //((ICloudStorgae)Doc).Save();

            //ILocalStorage Doc1 = new Document("Local Doc");
            //Doc1.Save();

            //ICloudStorgae Doc2 = new Document("Doc 2");
            //Doc2.Save();

            #endregion

            #region Default Implemented Method

            //IVehicle car = new Car("BMW");
            //IVehicle mot = new Motorcycle("Race");

            //car.Start();
            //car.Stop();
            //Console.WriteLine(car.GetInfo());
            //Console.WriteLine();
            //Console.WriteLine();
            //mot.Start();
            //mot.Stop();
            //Console.WriteLine(mot.GetInfo());

            //Motorcycle mot = new Motorcycle("Harley");
            //mot.Start();
            //mot.Stop();
            //mot.GetInfo();

            #endregion

            #region Abstract Class

            //// You Cannot Take Object ? -> Abstract Class
            ////Shape S = new Shape("Red"); 

            //Circle C = new Circle("Black" , 5);
            //Rectangle R = new Rectangle("Blue", 6, 4);

            //C.Area();
            //C.Perimeter();
            //C.Display();
            //C.Describe();

            //R.Area();
            //R.Perimeter();
            //R.Display();
            //R.Describe();

            //Shape[] shapes =
            //{
            //    new Circle("Red" , 5),
            //    new Rectangle("Green" , 5 , 3)
            //};


            #endregion

            #region Payment System

            PaymentMethod[] payments =
            {
                new CreditCardPayment(2000m),
                new CashPayment(1200m)
            };

            foreach (PaymentMethod payment in payments)
            {
                payment.Pay();
                payment.PrintReceipt();

                if (payment is IRefundable refund)
                    refund.Refund(); // Only With Credit Card
            }

            #endregion
        }
        
    }
}
