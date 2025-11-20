using PointClass;
namespace RectangleClass
{
    class Rectangle : Point
    {
        private double _width, _height;
        public Rectangle(string newColor, bool visibility, int x, int y, int width, int height) : base(newColor, visibility, x, y)
        {
            _width = width;
            _height = height;
        }
        public override double GetArea()
        {
            return _width*_height;
        }
        public override void PrintInfo()
        {
            Console.WriteLine($"\tПрямоугольник\nЦвет:{color}\nКоординаты:{x}|{y}\nВидимость:{visible}\nШирина:{_width}\nВысота:{_height}\nПлощвдь:{GetArea():F3}");
        }
    }
}
