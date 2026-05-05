namespace ClassLibrary1
{
    public class Converter
    {
        public static int Do(float x)
        {
            if (x > 100.0f)
                return 1000;
            if (x >= 0.0f && x <= 100.0f)
                return (int)x;
            if (x >= -50.0f && x < 0.0f)
                throw new ArgumentException();
            if (x >= -100.0f && x < -50.0f)
                return (int)x - 5;
            return -2000;
        }
    }
}
