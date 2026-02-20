using System;
using System.Reflection;
using System.Collections;

namespace XYcms.Common
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Enum)]
    public class EnumDescription : Attribute
    {
        // Fields
        private static Hashtable cachedEnum = new Hashtable();
        private string enumDisplayText;
        private int enumRank;
        private FieldInfo fieldIno;

        // Methods
        public EnumDescription(string enumDisplayText)
            : this(enumDisplayText, 5)
        {
        }

        public EnumDescription(string enumDisplayText, int enumRank)
        {
            this.enumDisplayText = enumDisplayText;
            this.enumRank = enumRank;
        }

        public static string GetEnumText(Type enumType)
        {
            EnumDescription[] customAttributes = (EnumDescription[])enumType.GetCustomAttributes(typeof(EnumDescription), false);
            if (customAttributes.Length != 1)
            {
                return string.Empty;
            }
            return customAttributes[0].EnumDisplayText;
        }

        public static string GetFieldText(object enumValue)
        {
            EnumDescription[] fieldTexts = GetFieldTexts(enumValue.GetType(), SortType.Default);
            foreach (EnumDescription description in fieldTexts)
            {
                if (description.fieldIno.Name == enumValue.ToString())
                {
                    return description.EnumDisplayText;
                }
            }
            return string.Empty;
        }

        public static string GetDescription(Enum value)
        {
            if (value == null)
            {
                throw new ArgumentException("value");
            }
            string description = value.ToString();
            var fieldInfo = value.GetType().GetField(description);
            var attributes = (EnumDescription[])fieldInfo.GetCustomAttributes(typeof(EnumDescription), false);
            if (attributes != null && attributes.Length > 0)
            {
                description = attributes[0].EnumDisplayText;
            }
            return description;
        }

        public static EnumDescription[] GetFieldTexts(Type enumType)
        {
            return GetFieldTexts(enumType, SortType.Default);
        }

        public static EnumDescription[] GetFieldTexts(Type enumType, SortType sortType)
        {
            EnumDescription[] descriptionArray = null;
            if (!cachedEnum.Contains(enumType.FullName))
            {
                FieldInfo[] fields = enumType.GetFields();
                ArrayList list = new ArrayList();
                foreach (FieldInfo info in fields)
                {
                    object[] customAttributes = info.GetCustomAttributes(typeof(EnumDescription), false);
                    if (customAttributes.Length == 1)
                    {
                        ((EnumDescription)customAttributes[0]).fieldIno = info;
                        list.Add(customAttributes[0]);
                    }
                }
                cachedEnum.Add(enumType.FullName, (EnumDescription[])list.ToArray(typeof(EnumDescription)));
            }
            descriptionArray = (EnumDescription[])cachedEnum[enumType.FullName];
            if (descriptionArray.Length <= 0)
            {
                throw new NotSupportedException("枚举类型[" + enumType.Name + "]未定义属性EnumValueDescription");
            }
            for (int i = 0; i < descriptionArray.Length; i++)
            {
                if (sortType == SortType.Default)
                {
                    return descriptionArray;
                }
                for (int j = i; j < descriptionArray.Length; j++)
                {
                    bool flag = false;
                    switch (sortType)
                    {
                        case SortType.DisplayText:
                            if (string.Compare(descriptionArray[i].EnumDisplayText, descriptionArray[j].EnumDisplayText) > 0)
                            {
                                flag = true;
                            }
                            break;

                        case SortType.Rank:
                            if (descriptionArray[i].EnumRank > descriptionArray[j].EnumRank)
                            {
                                flag = true;
                            }
                            break;
                    }
                    if (flag)
                    {
                        EnumDescription description = descriptionArray[i];
                        descriptionArray[i] = descriptionArray[j];
                        descriptionArray[j] = description;
                    }
                }
            }
            return descriptionArray;
        }

        // Properties
        public string EnumDisplayText
        {
            get
            {
                return this.enumDisplayText;
            }
        }

        public int EnumRank
        {
            get
            {
                return this.enumRank;
            }
        }

        public int EnumValue
        {
            get
            {
                return (int)this.fieldIno.GetValue(null);
            }
        }

        public string FieldName
        {
            get
            {
                return this.fieldIno.Name;
            }
        }

        // Nested Types
        public enum SortType
        {
            Default,
            DisplayText,
            Rank
        }
    }
}