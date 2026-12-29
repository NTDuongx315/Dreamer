using System.Linq;
using TMPro;
using UnityEngine;

public class UI_SkillTree : MonoBehaviour, ISaveable
{
    [SerializeField] private int skillPoint;
    [SerializeField] private TextMeshProUGUI skillPointText;
    [SerializeField] private UI_TreeConnectHandler[] parentNodes;
    private UI_TreeNode[] allNodes;
    public Player_SkillManager skillManager { get; private set; }

    private void Start()
    {
        UpdateAllConnections();
        UpdateSkillPointsUI();
    }

    private void UpdateSkillPointsUI()
    {
        skillPointText.text = skillPoint.ToString();
    }

    public void UnlockDefaultSkills()
    {
        allNodes = GetComponentsInChildren<UI_TreeNode>(true);
        skillManager = FindAnyObjectByType<Player_SkillManager>();
        
        foreach(var node in allNodes)
            node.UnlockDefaultSkill();
    }

    [ContextMenu("Tay Tuy")]
    public void RefundAllSkills()
    {
        UI_TreeNode[] nodes = GetComponentsInChildren<UI_TreeNode>();
        foreach (var node in nodes) node.Refund();
    }
    public bool EnoughPoint(int cost) => skillPoint >= cost;
    public void RemoveSkillPoint(int cost)
    {
        skillPoint -= cost;
        UpdateSkillPointsUI();
    }

    public void AddSkillPoint(int points)
    {
        skillPoint += points;
        UpdateSkillPointsUI();
    }

    [ContextMenu("Update")]
    public void UpdateAllConnections()
    {
        foreach (var node in parentNodes)
        {
            node.UpdateAllConnections(); 
        }
    }

    public void LoadData(GameData data)
    {
        skillPoint = data.skillPoint;

        foreach (var node in allNodes)
        {
            string skillDataName = node.skillData.name;
            if (data.skillTreeUI.TryGetValue(skillDataName, out bool unlocked) && unlocked)
                node.UnlockWithSaveData();
        }

        foreach (var skill in skillManager.allSkills)
        {
            if(data.skillUpgrade.TryGetValue(skill.GetSkillType(), out SkillUpgradeType upgradeType))
            {
                var upgradeNode =
                    allNodes.FirstOrDefault(node => node.skillData.upgradeData.upgradeType == upgradeType);
                
                if(upgradeNode != null)
                    skill.SetSkillUpgrade(upgradeNode.skillData);
            }
        }
    }

    public void SaveData(ref GameData data)
    {
        data.skillPoint = skillPoint;
        data.skillTreeUI.Clear();
        data.skillUpgrade.Clear();

        foreach (var node in allNodes)
        {
            string skillName = node.skillData.name;
            data.skillTreeUI[skillName] = node.isUnlocked;
        }

        foreach (var skill in skillManager.allSkills)
        {
            data.skillUpgrade[skill.GetSkillType()] = skill.GetSkillUpgrade();
        }
    }
}
