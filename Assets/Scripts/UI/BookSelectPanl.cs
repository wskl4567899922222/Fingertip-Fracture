using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BookSelectPanl : MonoBehaviour
{
    public Button CloseBtn;
    public ACC ACC;
    public WPM WPM;
    public InfiniteParallelogramSongScroll ScrollView;
    public Transform ParentClone;
    public SelectItem SelectItem;
    void Start()
    {
        InitBook();
        CloseBtn.onClick.AddListener(Close);
    }
    public static LevelDifficult ParseLevelDifficult(string s, LevelDifficult defaultValue = LevelDifficult.Easy)
    {
        if (string.IsNullOrWhiteSpace(s)) return defaultValue;

        s = s.Trim();

        // 统一大小写
        string lower = s.ToLowerInvariant();

        // 中文映射（按你项目里的叫法）
        if (s == "入门" || s == "简单" || s == "初级") return LevelDifficult.Easy;
        if (s == "进阶" || s == "普通" || s == "中级") return LevelDifficult.Normal;
        if (s == "困难" || s == "挑战" || s == "高级") return LevelDifficult.Hard;

        // 英文映射
        if (lower == "easy") return LevelDifficult.Easy;
        if (lower == "normal" || lower == "medium") return LevelDifficult.Normal;
        if (lower == "hard") return LevelDifficult.Hard;

        // 兼容枚举字符串（Easy/Normal/Hard）
        if (System.Enum.TryParse<LevelDifficult>(s, ignoreCase: true, out var v))
            return v;

        return defaultValue;
    }
    public void InitBook()
    {
        var helper = HelperMgr.Instance().GetHelper<BookHelper>();
        var length = helper.GetLength();
        for(int i=0;i<length;i++)
        {
            int index = i;
            var item = Instantiate(SelectItem,ParentClone);
            var name = helper.GetNameByIndex(index);
            
            item.BindBookIndex(index);
            var difficult = helper.GetDifficultByIndex(index);
            var itemdifficult=ParseLevelDifficult(difficult);
            item.Name.text = name;
            var selectName=PlayerPrefsUtil.GetString(GameConsts.KEY_SELECTED_BOOK);
            Debug.Log("选择的书籍"+selectName);
            item.SetSelected(name==selectName);
            item.UpdateDifficultImg(itemdifficult);
            item.gameObject.SetActive(true);
            
            
        }
    }
    public void Close()
    {
        this.gameObject.SetActive(false);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
