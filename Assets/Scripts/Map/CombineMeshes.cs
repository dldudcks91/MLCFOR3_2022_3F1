using UnityEngine;
using System.Collections;

public class CombineMeshes : MonoBehaviour
{

    // Use this for initialization

    void Start()
    {
        //MeshFilter[] meshFilters = GetComponentsInChildren<MeshFilter>();
        //CombineInstance[] combine = new CombineInstance[meshFilters.Length];

        //MeshRenderer[] meshRenderer = GetComponentsInChildren<MeshRenderer>();  //자신의 및 모든 하위 물체 모든 MeshRenderer 구성 요소 가져오는 중
        //Material[] mats = new Material[meshRenderer.Length];                    //새 재질 볼 배열

        //for (int i = 0; i < meshFilters.Length; i++)
        //{
        //    mats[i] = meshRenderer[i].sharedMaterial;                           //재질 볼 목록 가져오기

        //    combine[i].mesh = meshFilters[i].sharedMesh;
        //    combine[i].transform = meshFilters[i].transform.localToWorldMatrix;

        //    if (meshFilters[i].gameObject.name != gameObject.name)
        //        Destroy(meshFilters[i].gameObject);
        //}

        //transform.GetComponent<MeshFilter>().mesh = new Mesh();
        //transform.GetComponent<MeshFilter>().mesh.CombineMeshes(combine, false);//mesh.CombineMeshes 위해 추가합니다 false 매개 변수, 표시 결코 합병 을 하나의 격자 아니라 한 키가 격자 목록

        //transform.GetComponent<MeshRenderer>().sharedMaterials = mats;          //합병 후 GameObject 위해 지정된 재질

        //transform.gameObject.SetActive(true);
    }
}
