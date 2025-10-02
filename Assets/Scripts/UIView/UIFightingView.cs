using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class UIFightingView : UIBaseView
{
    private Button btnFire;
    private Button btnWalk;
    private Button btnCrouch;
    private Button btnRun;
    //Bottom区域
    public GameObject bottom;
    private Button btnGun;
    private Text txtbulletNum;
    private Image imgGun;

    private Text txtLeftNum;
    private Text txtKillNum;
   
   private Animator crosshairAnimator;
   private Image crosshairImage;

   

    
    protected override void OnFind()
    {
       // Find and assign UI components
       btnFire=transform.Find("btnFire").GetComponent<Button>();
       btnWalk=transform.Find("btnWalk").GetComponent<Button>();
       btnCrouch=transform.Find("btnCrouch").GetComponent<Button>();
       btnRun=transform.Find("btnRun").GetComponent<Button>();
       crosshairImage=transform.Find("Crosshair").GetComponent<Image>();
       crosshairAnimator=crosshairImage.GetComponent<Animator>();
       crosshairImage.gameObject.SetActive(false);
       bottom=transform.Find("Bottom").gameObject;
       btnGun=bottom.transform.Find("btnGun").GetComponent<Button>();
       txtbulletNum=btnGun.transform.Find("bulletNum").GetComponent<Text>();
       imgGun=btnGun.transform.Find("iconGun").GetComponent<Image>();

       txtLeftNum=TransformExtension.FindDeepChildTransform(this.transform,"txtLeftNum").GetComponent<Text>();
       txtKillNum=TransformExtension.FindDeepChildTransform(this.transform,"txtKillNum").GetComponent<Text>();

     
       
    }
    
   protected override void OnStart()
   {
    btnFire.onClick.AddListener(OnClickFire);
    btnWalk.onClick.AddListener(OnClickWalk);
    btnCrouch.onClick.AddListener(OnClickCrouch);
    btnRun.onClick.AddListener(OnClickRun);
    bottom.gameObject.SetActive(false);
    txtKillNum.text="0";
    
    EventCenter.Instance.AddListener<object>(EventName.EnemyDie,OnEnemyDie);


   


   }

   private void OnClickFire()
   {
    crosshairImage.gameObject.SetActive(true);
    FightingManager.Instance.player.OnFire();
    crosshairAnimator.Play("Crosshair"); //准星放大缩小的动画
   }

private void OnEnemyDie(object param)
{
    UpdateKillNum(FightingManager.Instance.player.roleData.killNum);

}



 
    //更新敌人数量
   public void UpdateEnemyNums(int remainNum, int numTotal)
   {
    txtLeftNum.text=remainNum.ToString()+"/"+numTotal.ToString();

   }
   public void UpdateKillNum(int killNum)
   {
    txtKillNum.text=killNum.ToString();
   }
   
   private void OnClickWalk()
   {
    FightingManager.Instance.player.animatorMgr.OnPlayerWalk(true);
   }
   private void OnClickCrouch()
   {
    FightingManager.Instance.player.animatorMgr.OnPlayerCrouch(true);
   }
   private void OnClickRun()
   {
    FightingManager.Instance.player.animatorMgr.OnPlayerRun(true);
   }
   
   public void SetBulletNum(WeaponItem weapon)
   {
    txtbulletNum.text=weapon.currentNum.ToString()+"/"+weapon.bulletNum;
   }
   public void SetWeaponIcon(WeaponItem weapon)
   {
    string iconName=weapon.iconName;
    imgGun.sprite=ResourceManager.Instance.GetLoadSprite(ResourcePath.transparentIcon,iconName);
   }

   protected override void OnClose()
    {
       
    }
    
}
