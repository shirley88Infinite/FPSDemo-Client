using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;



public class UIWeaponView : UIBaseView
{
    
    public GameObject scrollView;
    public Transform content;



    protected override void OnAwake()
    {
        base.OnAwake();
        scrollView = transform.Find("scPickUpWeapon").gameObject;
        content = transform.Find("scPickUpWeapon/Viewport/Content");
        scrollView.SetActive(false);
        
        
    }
   protected override void OnStart()
   {
    
    
     StartCoroutine(WaitForFightingManagerReady());
   }
   IEnumerator WaitForFightingManagerReady()
   {
    while (FightingManager.Instance == null)
    {
        yield return null;
    }
    
    FightingManager.Instance.OnNewChange += OnNewChange;
    OnNewChange(FightingManager.Instance.GetAreaWeapons());
   }
    public void OnNewChange(List<WeaponItem> areaWeapons)
    {

        
        if(areaWeapons.Count==0)
        {
            scrollView.SetActive(false);
            return;
        }
        if(areaWeapons.Count>0)
        {
            scrollView.SetActive(true);
            GameObject weapon1 = content.GetChild(0).gameObject;
            //weapon1.transform.Find("txtWeaponName").GetComponent<Text>().text=areaWeapons[0].weaponName;
            WeaponItem thisWeapon = areaWeapons[0]; // 👈 当前 weapon
            Image imgWeapon=weapon1.transform.Find("imgIcon").GetComponent<Image>();
            Text txtWeaponName=weapon1.transform.Find("txtWeaponName").GetComponent<Text>();
            txtWeaponName.text=thisWeapon.weaponName;
            imgWeapon.sprite = ResourceManager.Instance.GetLoadSprite(ResourcePath.iconPath,thisWeapon.iconName);
            Button btn = imgWeapon.transform.GetComponent<Button>();
           

            btn.onClick.RemoveAllListeners(); // 清除旧的监听，避免叠加
            btn.onClick.AddListener(() =>
            {
                  
                  OnClickWeapon(thisWeapon);
            });
        }
    }

private void OnClickWeapon(WeaponItem weapon)
{
    
    scrollView.SetActive(false);
    FightingManager.Instance.OnPickUpWeapon(weapon);
    FightingManager.Instance.player.animatorMgr.OnGunState(true);
}
}
