using UnityEngine.UI;
using TMPro;
using UnityEngine;

public class FloatingText : MonoBehaviour
{
    [SerializeField] Vector3 moveSpeed= new Vector3(0,1,0 );
    [SerializeField] float lifeTime = 1.0f;

    [SerializeField] Image icon;
    [SerializeField] TMP_Text text;
    [SerializeField] Color emptyIconColor;
    [SerializeField] Color hasIconColor;
    float currentLifeTime = 1.0f;

    public void Initialize(Vector3 position, string text,Color color, Sprite icon=null)
    {
        transform.position = position;

        if(icon)
        {
            this.icon.sprite = icon;
            this.icon.color = hasIconColor;

        }
        else
        {
            this.icon.color = emptyIconColor;
        }

        currentLifeTime = lifeTime;
        this.text.text = text;
        this.text.color = color;
        gameObject.SetActive(true);
        transform.forward =Camera.main.transform.forward;
    }

    // Update is called once per frame
    void Update()
    {
        currentLifeTime -= Time.deltaTime;
        if (currentLifeTime <= 0)
            gameObject.SetActive(false);
        transform.position = transform.position + moveSpeed * Time.deltaTime;
    }

   // void LateUpdate()
    //{
  //      transform.forward = Camera.main.transform.forward;
   // }
}
