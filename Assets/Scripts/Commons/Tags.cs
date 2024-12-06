using System.Collections.Generic;

namespace Main
{
    public enum TagsEnum
    {
        CameraBound,
        Ground,
        Player,
        Enemy
    }

    public static class Tags
    {
        private static Dictionary<TagsEnum, string> _tagsDict = new Dictionary<TagsEnum, string>();

        public static string Tag(TagsEnum tag)
        {
            if (_tagsDict.ContainsKey(tag))
            {
                return _tagsDict[tag];
            }

            _tagsDict[tag] = tag.ToString();
            return _tagsDict[tag];
        }
    }
}