namespace OOP_Explaination
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string PatientName;
            int PatientAge;
            int PatientId;
            string PatientBloodType;
            string gender;



            Human k = new Human(); //instance, object
            k.Name = "karim";
            k.gender = "male";
            k.age = 30;
            k.BloodType = "A+";
            k.nationality = "Engaland";
            k.speaking();



            Human n = new Human();
            n.Name = "naila";
            n.gender = "female";
            n.age = 22;
            n.BloodType = "A+";
            n.nationality = "Oman";
            n.speaking();

            //////////////////////////////////////////////////////////
            
            square sq1 = new square();
            sq1.length= 2;
           Console.WriteLine( sq1.area() );
            Console.WriteLine(sq1.circum());



            square sq2 = new square();
            sq1.length = 5;
            Console.WriteLine(sq2.area());
            Console.WriteLine(sq2.circum());


            student x = new student();

            Console.WriteLine("enter your name");  
            string name = Console.ReadLine();   
            student y = new student(name);

        }
    }
    class Human   //template, class
    {
        //attributes
        public string Name;
        public  int age;
        public DateOnly birthdate;
        public string BloodType;
        public string gender;
        public string nationality;


        // behaviours
        public void speaking()
        {
            if(nationality == "Oman")
            {
                Console.WriteLine("am arabic speaker");

            }
            else
            {
                Console.WriteLine("am not arabic speaker");
            }
        }
        public void eating()
        {


        }
    }

    //inhertance
    class patient : Human //inhertance, human=> base class , patient=> sub class
    {
        public string diagnose;
        public string dept;
    }

    class square
    {

       public int length;

        public double  area()
        {
            return Math.Pow(length, 2);
        }

        public double circum()
        {
            return length * 4;
        }


    }



   class student
    {

        public string name;
        public int age;
        public double gpa;
        public string nationality ="Oman";  //default value of attribute

        //public student()               // default constructor ==> automatic hidden
        //{

        //}
        public student() // parameter less constructor
        {


        }

        public student(string n) // parameterized constructor
        {

            name = n;
        }


    }


}
