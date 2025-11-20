using FigureClass;
namespace PointClass
{
    class Point : Figure
    {
        public Point(string newColor, bool visibility, int x, int y) : base(newColor,visibility,x,y){}
        public override void PrintInfo()
        {
            Console.WriteLine($"\tТочка\nЦвет:{color}\nКоординаты:{x}|{y}\nВидимость:{visible}");
        }
    }
}