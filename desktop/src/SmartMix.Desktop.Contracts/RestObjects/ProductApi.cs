namespace BSU.API.Data.RestObjects
{
    using System;
    using System.Runtime.Serialization;

    /// <summary>
    /// Продукция (продукт)
    /// </summary>
    [DataContract]
    public class ProductApi : BaseInfoApi
    {
        /// <summary>
        /// Объем изделия
        /// </summary>
        [DataMember(IsRequired = true)]
        public float Volume { get; set; }

        /// <summary>
        /// Набор слоёв изделия
        /// </summary>
        [DataMember(IsRequired = true)]
        public LayerProductApi[] Layers { get; set; }

        /// <inheritdoc/>
        public static explicit operator ProductApi(Product obj)
        {
            if (obj == null) return null;

            ProductApi model = BaseInfoApi.ConvertFrom<ProductApi>(obj, ignore: true);
            model.Volume = obj.Volume;
            model.Layers = Array.ConvertAll(obj.Layers, x => (LayerProductApi)x);

            return model;
        }
    }
}
