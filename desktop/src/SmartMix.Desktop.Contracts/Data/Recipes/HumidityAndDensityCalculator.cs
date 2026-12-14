using BSU.Utils.Helpers;
using System.Collections.Generic;
using System.Linq;

namespace BSU.API.Data.Recipes
{
    /// <summary>
    /// 
    /// </summary>
    public class HumidityAndDensityCalculator : ICalculator<RecipeStructure[], IEnumerable<RecipeStructure>>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="realVolume">Реальный объем</param>
        /// <returns></returns>
        public RecipeStructure[] Calculate(IEnumerable<RecipeStructure> value, out float realVolume)
        {
            float currentDelta;
            float waterDelta = 0;
            realVolume = 0;

            var recipeStructures = value as RecipeStructure[] ?? value.ToArray();
            foreach (RecipeStructure recipeStructure in recipeStructures)
            {
                recipeStructure.RecalculatedAmount = recipeStructure.Amount;

                if ( Helpers.Helper.IsIndustrialMaterial(recipeStructure.Component.IdType) &&
                    recipeStructure.Component.Id != Constants.NewItemId &&
                    recipeStructure.Component.Humidity > 0.001)
                {
                    currentDelta = recipeStructure.Amount * recipeStructure.Component.Humidity / 100;
                    recipeStructure.RecalculatedAmount += currentDelta;
                    waterDelta += currentDelta;
                }
                else
                {
                    if (recipeStructure.Component.Id == Constants.NewItemId) //Если компонент "пустышка"
                    {
                        recipeStructure.RecalculatedAmount = recipeStructure.RecalculatedAmount2 = recipeStructure.Amount = float.NaN;
                    }
                    else //если не "пустышка", но и не ИМ (выше проверка на ИМ)
                    {
                        recipeStructure.RecalculatedAmount = recipeStructure.Amount;
                    }
                }

                if (!float.IsNaN(recipeStructure.Component.Density) && recipeStructure.Component.Density > 0 &&
                    !float.IsNaN(recipeStructure.Amount))
                {
                    recipeStructure.RecalculatedAmount2 = recipeStructure.Amount / recipeStructure.Component.Density;
                    realVolume += recipeStructure.RecalculatedAmount2;
                }
            }

            realVolume /= 1000;// перевод в кубы(Плотность в компоненте кг\л)

            RecipeStructure[] waters = recipeStructures.Where(w => w.Component.IdType == (int)ComponentType.Water).ToArray();

            float waterWeightsSum = waters.Sum(w => CommonHelper.CheckValue(w.Amount,0));

            foreach (RecipeStructure water in waters)
            {
                if (!float.IsNaN(water.Amount))
                {
                    float k = water.Amount / waterWeightsSum;
                    water.RecalculatedAmount = water.Amount - (waterDelta * k);
                }
            }

            return recipeStructures;
        }
    }
}