using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Assignment_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region First Project
            //Console.WriteLine("Enter coordinates for Point 1:");
            //int.TryParse(Console.ReadLine(), out int x1);
            //int.TryParse(Console.ReadLine(), out int y1);
            //int.TryParse(Console.ReadLine(), out int z1);

            //Console.WriteLine("Enter coordinates for Point 2:");
            //int.TryParse(Console.ReadLine(), out int x2);
            //int.TryParse(Console.ReadLine(), out int y2);
            //int.TryParse(Console.ReadLine(), out int z2);

            //Point3D P1 = new Point3D(x1, y1, z1);
            //Point3D P2 = new Point3D(x2, y2, z2);

            //Console.WriteLine(P1.ToString());
            //Console.WriteLine(P2.ToString());

            //Console.WriteLine(P1 == P2 ? "Points are equal" : "Points are different");

            //Point3D[] points = {
            //    new Point3D(2,3,1),
            //    new Point3D(1,5,2),
            //    new Point3D(1,2,3),
            //    new Point3D(3,1,4)
            //};

            //Array.Sort(points);

            //Console.WriteLine("Sorted Points:");
            //foreach (var p in points)
            //    Console.WriteLine(p);

            //Point3D clone = (Point3D)P1.Clone();
            //Console.WriteLine($"Cloned point: {clone}");
            #endregion
            #region Second Project
            //Console.WriteLine(Maths.Add(10, 5));
            //Console.WriteLine(Maths.Subtract(10, 5));
            //Console.WriteLine(Maths.Multiply(10, 5));
            //Console.WriteLine(Maths.Divide(10, 0));
            #endregion
            #region Third Project
            Console.Write("Enter user type (Regular, Premium, Guest): ");
            string userType = Console.ReadLine().ToLower();

            User user = userType switch
            {
                "regular" => new RegularUser(),
                "premium" => new PremiumUser(),
                _ => new GuestUser()
            };

            Console.Write("Enter product price: ");
            decimal price = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Enter quantity: ");
            int quantity = Convert.ToInt32(Console.ReadLine());

            Discount discount = user.GetDiscount();
            decimal discountAmount = discount.CalculateDiscount(price, quantity);
            decimal total = (price * quantity) - discountAmount;

            Console.WriteLine($"\nUser Type: {userType}");
            Console.WriteLine($"Discount Type: {discount.Name}");
            Console.WriteLine($"Discount Amount: {discountAmount:C}");
            Console.WriteLine($"Final Price: {total:C}");

            #endregion
        }

    }
}
