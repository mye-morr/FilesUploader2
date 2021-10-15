using FilesUploader.Models.ComputeEngine.PenaltyInfo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities.JsonConverters
{
    public class PenaltyTypesConverter : JsonConverter
    {
        #region public override bool CanConvert(Type objectType)
        public override bool CanConvert(Type objectType)
        {
            //assume we can convert to anything for now
            return true;
        }
        #endregion

        #region public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {           
            //explicitly specify the concrete type we want to create
            return serializer.Deserialize(reader);
        }
        #endregion

        #region public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            // use the default serialization
            serializer.Serialize(writer, value);
        }
        #endregion
    }
}