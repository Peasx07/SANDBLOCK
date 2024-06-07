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
   public string[] ColorB1, ColorB2, ColorMed, ColorSmall1, ColorSmall2, ColorTrep, ColorSqure;
   public float[] SDisX1, SDisX2, SDisX3, SDisX4, SDisX5;
   public float[] SDisY1, SDisY2, SDisY3, SDisY4, SDisY5;
   public string[] Sim1, Sim2, Sim3, Sim4, Sim5;
   public string[] Sn1, Sn2, Sn3, Sn4, Sn5;
   public List<List<float>> DistanceX;
   public List<List<float>> DistanceY;
   public List<List<float>> RotedBp;
   public int[] point { get; set; }
   public int[] actionbp { get; set; }

   public float[] scale { get; set; }
   public string[] ob_name { get; set; }

}
