using FilesUploader.Models.ComputeEngine;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FilesUploader.Utilities.JsonConverters
{
    public class EntryTypesListConverter : JsonConverter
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
            if(objectType == typeof(Dictionary<DateTime, List<IUserEntry>>))
            {
                return GetDictionary(reader, objectType, existingValue, serializer);
            }
            else
            if(objectType == typeof(List<IUserEntry>))
            {
                return GetList(reader, serializer);
            }            
            else
            {
                throw new Exception("Unexpected object type");
            }
        }
        #endregion

        private Dictionary<DateTime, List<IUserEntry>> GetDictionary(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.StartArray)
            {
                reader.Read();
                if (reader.TokenType == JsonToken.EndArray)
                    return new Dictionary<DateTime, List<IUserEntry>>();
                else
                    throw new JsonSerializationException("Non-empty JSON array does not make a valid Dictionary!");
            }
            else if (reader.TokenType == JsonToken.Null)
            {
                return null;
            }
            else if (reader.TokenType == JsonToken.StartObject)
            {
                Dictionary<DateTime, List<IUserEntry>> entries = new Dictionary<DateTime, List<IUserEntry>>();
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
                    var entriesList = GetList(reader, serializer);

                    entries.Add(dateKey, entriesList);
                    reader.Read();
                }

                return entries;
            }
            else
            {
                throw new JsonSerializationException("Unexpected token!");
            }
        }

        private List<IUserEntry> GetList(JsonReader reader, JsonSerializer serializer)
        {
            List<IUserEntry> entries = new List<IUserEntry>();

            // deserialize the incoming list of column configuration
            var obj = serializer.Deserialize<dynamic>(reader);

            // go over each column we got
            if(obj != null)
            {
                for (var inx = 0; inx < obj.Count; inx++)
                {
                    // object to return
                    IUserEntry entry = null;
                    if (obj[inx] != null)
                    {
                        var objType = (EntryTypes)Enum.Parse(typeof(EntryTypes), obj[inx].ObjectType.Value.ToString());
                        string json = obj[inx].ToString();

                        switch (objType)
                        {
                            case EntryTypes.Event:
                                {
                                    entry = JsonConvert.DeserializeObject<UserEvent>(json); break;
                                }

                            case EntryTypes.Schedule:
                                {
                                    entry = JsonConvert.DeserializeObject<UserSchedule>(json); break;
                                }
                        }

                        entries.Add(entry);
                    }
                }
            }

            return entries;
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