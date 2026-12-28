using System.Linq;
using System.Reflection;
using OSK.Petra.Settings.Attributes;
using OSK.Petra.Settings.Models;

namespace OSK.Petra.Settings.Internal.Services;

internal class SingleChoiceSettingFactory<TValue> : SettingFactory<SingleChoiceSettingAttribute<TValue>>
{
    #region Constructors

    public SingleChoiceSettingFactory()
    {
    }

    #endregion

    #region SettingFactory Overrides

    protected override ISetting BuildSetting(PropertyInfo propertyInfo, string name, string? description, string? category, object? initialValue, SingleChoiceSettingAttribute<TValue>? settingAttribute)
    {
        var choiceAttributes = propertyInfo.GetCustomAttributes<ChoiceAttribute<TValue>>().ToArray();

        var defaultAttribute = choiceAttributes.FirstOrDefault(attribute => attribute.IsDefault)
            ?? choiceAttributes.FirstOrDefault(attribute => Equals(attribute.Value, initialValue))
            ?? choiceAttributes.FirstOrDefault();
        var choiceDefault = defaultAttribute is null
            ? default
            : defaultAttribute.Value;

        return new SingleChoiceSetting<TValue>(name, description, category,
            choiceAttributes.Select(choice => new SettingChoice<TValue>() { Name = choice.Name, Description = choice.Description, Value = choice.Value }), choiceDefault);
    }

    #endregion
}
