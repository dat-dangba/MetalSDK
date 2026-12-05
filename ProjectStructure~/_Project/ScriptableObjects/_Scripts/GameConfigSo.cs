using Metal;
using UnityEngine;

[CreateAssetMenu(fileName = "NewGameConfigSo", menuName = "ScriptableObject/GameConfigSo", order = 1)]
public class GameConfigSo : BaseBuildConfig
{
    public string email_feedback = "feedback@gmail.com";
    public string link_policy = "https://www.google.com";
}
