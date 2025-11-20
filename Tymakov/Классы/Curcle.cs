using PointClass;
namespace CircleClass
{
    class Circle : Point
    {
        private double _radius;
        public Circle(string newColor, bool visibility, int x, int y, double radius) : base(newColor, visibility, x, y) 
        {
            _radius = radius;
        }
        public override double GetArea()
        {
            return _radius*_radius*Math.PI;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"\tКруг\nЦвет:{color}\nКоординаты центра:{x}|{y}\nВидимость:{visible}\nРадиус:{_radius}\nПлощадь:{GetArea():F3}");
        }
    }
}