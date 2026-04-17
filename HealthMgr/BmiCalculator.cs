namespace HealthMgr
{
    public class BmiCalculator
    {
        public int Weight { get; set; }
        public int Height { get; set; }
        public float BMI
        {
            get
            {
                return Calculate();
            }
        }


        public float Calculate()
        {
            return Calculate(Weight, Height);
        }

        public float Calculate(int weight, int height)
        {
            if (weight <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be greater than 0.");
            }

            if (height <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(height), "Height must be greater than 0.");
            }

            float heightInMeter = height / 100f;
            float result = weight / (heightInMeter * heightInMeter);

            return result;
        }
    }
}