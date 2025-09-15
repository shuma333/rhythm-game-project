using UnityEngine;

public class CL1 : MonoBehaviour
{
	void Start(){
	
	}
	
	void Update()
	{
		if(Input.GetKey("d"))
		{	this.transform.localScale = new Vector3(0.9625f,0.000001f, 5.67f);
			this.transform.localScale = this.transform.localScale;
		}
		else{
			transform.localScale = Vector3.zero;
			
			        }
    }
}
