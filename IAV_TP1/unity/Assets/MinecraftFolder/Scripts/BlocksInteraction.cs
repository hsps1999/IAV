using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BlocksInteraction : MonoBehaviour
{
    
    public Camera cam;
    public Toolbar tool;

    public TextMeshProUGUI counter;
    // contador de blocos de ouro
    private int goldCounter = 0;

    public Animator transition;
    public GameObject canvas;

    enum InteractionType { DESTROY, BUILD}
    InteractionType interactionType;

    // Update is called once per frame
    void Update()
    {
        bool interaction = Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1);
        if (interaction) { 
            interactionType = Input.GetMouseButtonDown(0) ? InteractionType.DESTROY : InteractionType.BUILD;
            RaycastHit hit;
            if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 10))
            {
                string chunkName = hit.collider.gameObject.name;
                float chunkx = hit.collider.gameObject.transform.position.x;
                float chunky = hit.collider.gameObject.transform.position.y;
                float chunkz = hit.collider.gameObject.transform.position.z;

                Vector3 hitBlock;
                if (interactionType == InteractionType.DESTROY)
                {
                    hitBlock = hit.point - hit.normal / 2f;
                }
                else
                {
                    hitBlock = hit.point - hit.normal / 2f;
                }
                int blockx = (int)(Mathf.Round(hitBlock.x) - chunkx);
                int blocky = (int)(Mathf.Round(hitBlock.y) - chunky);
                int blockz = (int)(Mathf.Round(hitBlock.z) - chunkz);

                Chunk c;
                if (World.chunkDict.TryGetValue(chunkName, out c))
                {
                    if (interactionType == InteractionType.DESTROY)
                    {
                        if (c.chunkdata[blockx, blocky, blockz].getBlocktype() == Block.BlockType.GOLD) // Verifica se é um bloco de ouro 
                        {
                            goldCounter++;
                            counter.text = goldCounter.ToString();
                            
                            if (goldCounter == 3)
                            {
                                Destroy(canvas);
                                LoadNextLevel();
                            }
                            
                        } 
                        c.chunkdata[blockx, blocky, blockz].SetType(Block.BlockType.AIR);
                    }
                    else
                    {
                        GameObject gameObj = GameObject.Find("Toolbar");
                        tool = gameObj.GetComponent<Toolbar>();

                        int slot = tool.getSlotBlock().getSelectedBlock();
                        switch (slot)
                        {
                            case 0:
                                c.chunkdata[blockx, blocky + 1, blockz].SetType(Block.BlockType.GRASS);
                                break;
                            case 1:
                                c.chunkdata[blockx, blocky + 1, blockz].SetType(Block.BlockType.STONE);
                                break;
                            case 2:
                                c.chunkdata[blockx, blocky + 1, blockz].SetType(Block.BlockType.DIRT);
                                break;
                        }
                           
                        
                    }
                        
                    DestroyImmediate(c.goChunk.GetComponent<MeshFilter>());
                    DestroyImmediate(c.goChunk.GetComponent<MeshRenderer>());
                    DestroyImmediate(c.goChunk.GetComponent<MeshCollider>());
                    c.DrawChunk();
                }

                List<string> updates = new List<string>();
                updates.Add(chunkName);

                if (blockx == 0)
                    updates.Add(World.CreateChunkName(new Vector3(chunkx - World.chunkSize, chunky, chunkz)));
                if(blockx == World.chunkSize - 1)
                    updates.Add(World.CreateChunkName(new Vector3(chunkx + World.chunkSize, chunky, chunkz)));
                if (blocky == 0)
                    updates.Add(World.CreateChunkName(new Vector3(chunkx, chunky - World.chunkSize, chunkz)));
                if (blocky == World.chunkSize - 1)
                    updates.Add(World.CreateChunkName(new Vector3(chunkx, chunky + World.chunkSize, chunkz)));
                if (blockz == 0)
                    updates.Add(World.CreateChunkName(new Vector3(chunkx, chunky, chunkz - World.chunkSize)));
                if (blockz == World.chunkSize - 1)
                    updates.Add(World.CreateChunkName(new Vector3(chunkx, chunky, chunkz + World.chunkSize)));

                foreach(string cname in updates)
                {
                    if (World.chunkDict.TryGetValue(cname, out c))
                    {
                        DestroyImmediate(c.goChunk.GetComponent<MeshFilter>());
                        DestroyImmediate(c.goChunk.GetComponent<MeshRenderer>());
                        DestroyImmediate(c.goChunk.GetComponent<MeshCollider>());
                        c.DrawChunk();
                    }
                }
            }
        }
    }

    public void LoadNextLevel()
    {
        StartCoroutine(LoadLevel(SceneManager.GetActiveScene().buildIndex + 1));
    }

    IEnumerator LoadLevel(int levelIdx)
    {
        transition.SetTrigger("Start");
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(levelIdx);
    }
}
