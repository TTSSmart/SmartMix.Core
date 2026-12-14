namespace BSU.API.Data.Recipes
{
    public interface ICalculator<TResult, TValue>
    {
        TResult Calculate(TValue value, out float koeffDensity);
    }
}