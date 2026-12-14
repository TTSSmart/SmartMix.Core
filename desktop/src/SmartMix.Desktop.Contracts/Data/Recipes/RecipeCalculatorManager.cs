using System.Collections.Generic;

namespace BSU.API.Data.Recipes
{
    /// <summary>
    /// 
    /// </summary>
    public class RecipeCalculatorManager
    {
        private static readonly RecipeCalculatorManager _instance;
        private readonly ICalculator<RecipeStructure[], IEnumerable<RecipeStructure>> _defaultRecipeHumidityAndDensityCalculator;

        static RecipeCalculatorManager()
        {
            _instance = new RecipeCalculatorManager();
        }

        /// <summary>
        /// 
        /// </summary>
        public RecipeCalculatorManager()
        {
            _defaultRecipeHumidityAndDensityCalculator = new HumidityAndDensityCalculator();
        }

        /// <summary>
        /// 
        /// </summary>
        public static RecipeCalculatorManager Instance
        {
            get { return _instance; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public ICalculator<RecipeStructure[], IEnumerable<RecipeStructure>> GetRecipeHumidityAndDensityCalculator()
        {
            return _defaultRecipeHumidityAndDensityCalculator;
        }
    }
}