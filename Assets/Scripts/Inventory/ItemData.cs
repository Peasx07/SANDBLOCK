using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemData
{
   public int[] i_id { get; set; }
   public string[] image { get; set; }
   public int[] tan_id { get; set; }
   public int[] action { get; set; }
   public int[] i_status { get; set; }
   public float[] PosX { get; set; }
   public float[] PosY { get; set; }
   public float[] PosZ { get; set; }
   public int[] Roted { get; set; }
   public int[] BirdRotedStage { get; set; }
   public int[] RabbitRotedStage { get; set; }
   public int[] BoatRotedStage { get; set; }
   public int[] BoatStandPoint { get; set; }
   public List<List<string>> Color;
   public List<List<int>> SId;
   public List<List<float>> SDisX;
   public List<List<float>> SDisY;
   public List<List<string>> Sim;
   public List<List<string>> Sn;
   public List<List<int>> SRo;
   public List<List<float>> SSc;
   public List<List<float>> DistanceX;
   public List<List<float>> DistanceY;
   public List<List<float>> RotedBp;
   public int[] point { get; set; }
   public int[] actionbp { get; set; }

   public float[] scale { get; set; }
   public string[] ob_name { get; set; }

}
