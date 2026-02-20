using System;
using System.Collections.Generic;
using System.Text;

namespace XYcms.Common
{
    public enum FilterOptions
    {
        HoldChinese = 4,
        HoldLetter = 2,
        HoldNumber = 1,
        SBCToDBC = 8
    }
    public enum FieldType
    {
        None,
        TextType,
        MultipleTextType,
        MultipleHtmlTextType,
        ListBoxType,
        NumberType,
        MoneyType,
        DateTimeType,
        LookType,
        LinkType,
        BoolType,
        CountType,
        PictureType,
        FileType,
        ColorType,
        NodeType,
        TemplateType,
        InfoType,
        AuthorType,
        SourceType,
        KeywordType,
        OperatingType,
        SkinType,
        DownServerType,
        SpecialType,
        StatusType,
        ProductType,
        Producer,
        Trademark,
        ContentType,
        TitleType,
        MultiplePhotoType,
        Property,
        ProductStyle,
        SelectUser,
        IPType,
        UserNameType
    }
}
