using tyuiu.cources.programming.interfaces.Sprint1;
namespace Tyuiu.LatyntsevPA.Sprint1.Task0.V30.Lib
{
    public class DataService : ISprint1Task0V30

    {
        public int Calculate()
        {
            return (20 * 5 - 4); // 96
        }

        double ISprint1Task0V30.Calculate()
        {
            return 20 * 5 - 4;
        }
    }
}