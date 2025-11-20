using FigureInterface;
using System.Diagnostics.Tracing;
namespace FigureClass
{
    public abstract class Figure : IFigure
    {
        protected string color;
        protected int x, y;
        protected bool visible;
        public Figure(string newColor, bool visibility, int x, int y)
        {
            color = newColor;
            visible = visibility;
            this.x = x;
            this.y = y;
        }
        public void MoveToHorizontal(int distance)
        {
            x += distance;
        }
        public void MoveToVertical(int distance)
        {
            y += distance;
        }
        public void ChoiceColor(string newColor)
        {
            color = newColor;
        }
        public bool Visible()
        {
            return visible;
        }
        public abstract void PrintInfo();
        public virtual double GetArea()
        {
            return -1;
        }
    }
}