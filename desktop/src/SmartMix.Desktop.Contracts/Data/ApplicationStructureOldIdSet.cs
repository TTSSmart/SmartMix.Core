using System.Runtime.Serialization;

namespace BSU.API.Data
{
    /// <summary>Заявка</summary>
    [DataContract]
    public class ApplicationStructureOldIdSet : ICloneable<ApplicationStructureOldIdSet>
    {
        /// <summary>Номер заявки</summary>
        [DataMember(IsRequired = true)]
        public int IdApplication { get; set; }

        /// <summary>номер клиента</summary>
        [DataMember(IsRequired = true)]
        public int ClientOldId { get; set; }

        /// <summary>номер машины</summary>
        [DataMember(IsRequired = true)]
        public int CarOldId { get; set; }

        /// <summary>номер рецепта</summary>
        [DataMember(IsRequired = true)]
        public int RecipeOldId { get; set; }

        /// <summary>номер пользователя</summary>
        [DataMember(IsRequired = true)]
        public int UserOldId { get; set; }

        /// <summary>номер пользователя</summary>
        [DataMember(IsRequired = true)]
        public int OrderNumber { get; set; }

        public ApplicationStructureOldIdSet Clone()
        {
            return new ApplicationStructureOldIdSet()
            {
                IdApplication = IdApplication,
                CarOldId = CarOldId,
                ClientOldId = ClientOldId,
                RecipeOldId = RecipeOldId,
                UserOldId = UserOldId,
                OrderNumber = OrderNumber
            };
        }
    }
}
