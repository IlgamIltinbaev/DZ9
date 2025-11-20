namespace FigureInterface
{
    public interface IFigure
    {
        void MoveToHorizontal(int distance);
        void MoveToVertical(int distance);
        void ChoiceColor(string color);
        bool Visible();
        void PrintInfo();
    }
}
