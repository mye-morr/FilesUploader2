using FilesUploader.Models.ComputeEngine.PenaltyInfo;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities.JsonConverters
{
    public class PenaltyInfoListTypeConverter : JsonConverter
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
            if (reader.TokenType == JsonToken.StartArray)
            {
                reader.Read();
                if (reader.TokenType == JsonToken.EndArray)
                    return new Dictionary<DateTime, List<IPenaltyInfo>>();
                else
                    throw new JsonSerializationException("Non-empty JSON array does not make a valid Dictionary!");
            }
            else if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }
            else if (reader.TokenType == JsonToken.StartObject)
            {
                Dictionary<DateTime, List<IPenaltyInfo>> penalties = new Dictionary<DateTime, List<IPenaltyInfo>>();
                reader.Read();
                while (reader.TokenType != JsonToken.EndObject)
                {
                    if (reader.TokenType != JsonToken.PropertyName)
                        throw new JsonSerializationException("Unexpected token!");
                    string key = (string)reader.Value;
                    
                    // read next part
                    reader.Read();
                    //if (reader.TokenType != JsonToken.String)
                    //    throw new JsonSerializationException("Unexpected token!");
                    //string value = (string)reader.Value;

                    var dateKey = DateTime.Parse(key);//.ToUniversalTime();
                    var penaltiesList = GetList(reader, serializer);

                    penalties.Add(dateKey, penaltiesList);
                    reader.Read();
                }

                return penalties;
            }
            else
            {
                throw new JsonSerializationException("Unexpected token!");
            }
        }
        #endregion

        private List<IPenaltyInfo> GetList(JsonReader reader, JsonSerializer serializer)
        {
            List<IPenaltyInfo> penalties = new List<IPenaltyInfo>();

            // deserialize the incoming list of column configuration
            var obj = serializer.Deserialize<dynamic>(reader);

            // go over each column we got
            for (var inx = 0; inx < obj.Count; inx++)
            {
                // object to return
                IPenaltyInfo penaltyInfo = null;
                var objType = (PenaltyInfoTypes)Enum.Parse(typeof(PenaltyInfoTypes), obj[inx].Type.Value.ToString());
                string json = obj[inx].ToString();

                switch (objType)
                {
                    case PenaltyInfoTypes.General:
                        {
                            penaltyInfo = JsonConvert.DeserializeObject<GeneralPenaltyInfo>(json); break;
                        }

                    case PenaltyInfoTypes.Habit:
                        {
                            penaltyInfo = JsonConvert.DeserializeObject<GeneralPenaltyInfo>(json); break;
                        }

                    case PenaltyInfoTypes.Schedule:
                        {
                            penaltyInfo = JsonConvert.DeserializeObject<GeneralPenaltyInfo>(json); break;
                        }

                    case PenaltyInfoTypes.StepGoal:
                        {
                            penaltyInfo = JsonConvert.DeserializeObject<GeneralPenaltyInfo>(json); break;
                        }

                    case PenaltyInfoTypes.TimedGoal:
                        {
                            penaltyInfo = JsonConvert.DeserializeObject<GeneralPenaltyInfo>(json); break;
                        }

                    case PenaltyInfoTypes.TimedStepGoal:
                        {
                            penaltyInfo = JsonConvert.DeserializeObject<GeneralPenaltyInfo>(json); break;
                        }
                }

                penalties.Add(penaltyInfo);

            }

            return penalties;
        }

        #region public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            // use the default serialization
            serializer.Serialize(writer, value);
        }
        #endregion
    }
}