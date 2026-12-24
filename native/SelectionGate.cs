// 画面が替わった後、前の画面で押していたボタンを全部離すまで、新しい操作を受けない。
class SelectionGate
{
    bool armed = false;

    public bool Armed() => armed;

    public void Reset() { armed = false; }

    public void Update(bool select, bool returnToList, bool exitMenu)
    {
        if (!select && !returnToList && !exitMenu) armed = true;
    }
}
