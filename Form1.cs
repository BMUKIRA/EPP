/********************************************************
 * Copyright(C), 1995-2019, Shenzhen Keyu Co., Ltd.
 * FileName: KY3688H EPP DEMO C#
 * Author: Jaffery  Version: 1.0  Date:2019.01.15 
 * Contact: mylife51@vip.qq.com / jafferyxu@szkeyu.com
 * Web: www.szkeyu.com
********************************************************/
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace KY3688H_DEMO
{
    public partial class Form1 : Form
    {
    	int iST;
        byte g_Prt1 = 0x77;

        [DllImport("KY3688H_API.dll",CallingConvention=CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_OPENPORT(int com, int baudrate);
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_CLOSEPORT();
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_SETPRT(byte P1, byte P2);
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_LOADKEY(int keyenkeyno, int keyno, int usage, int algorithm, byte[] key, int len, byte[] kcv);
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_GETPIN(int min, int max, int autoend, int timeout);
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_READCODE(byte[] code);
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_GETPINBLOCK(int keyno, int algorithm, int format, byte[] pan, int panlen, byte[] rst);
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_GETDATA();
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_CANCEL();
        [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int LIB_EPP_KY3688H_GET_KCV(int keyno, byte[] rst);

        /*       //int LIB_EPP_KY3688H_ASCTOBCD(char * ins, unsigned char * ous, int ilen);
               [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
               public static extern int LIB_EPP_KY3688H_ASCTOBCD(byte[] ins, byte[] ous, int ilen);
               //int LIB_EPP_KY3688H_ACTIVATE(unsigned char *code);
               [DllImport("KY3688H_API.dll", CallingConvention = CallingConvention.Cdecl)]
               public static extern int LIB_EPP_KY3688H_ACTIVATE(byte[] code);*/

        public Form1()
        {
            InitializeComponent();
        }
        
        public void d_dpStatus(string msg)
        {
            t_status.Text = msg;
        }

        public void d_dpCode(int code)
        {
            t_status.Text = "Error code=" + code.ToString("d");
        }

        private void b_openport_Click(object sender, EventArgs e)
        {
            int icom = Convert.ToInt32(t_com.Text);
            iST = LIB_EPP_KY3688H_OPENPORT(icom, 115200);
            if (iST == 0) d_dpStatus("open port suc.");
            else d_dpCode(iST);
        }

        private void b_closeport_Click(object sender, EventArgs e)
        {
            iST = LIB_EPP_KY3688H_CLOSEPORT();
            if (iST == 0) d_dpStatus("close port suc.");
            else d_dpCode(iST);
        }

        private void b_loadkeys_Click(object sender, EventArgs e)
        {
            //Master KEY
            //CLEAR = 95BACC82BAD5A0C21C707DE741A44A3F     *** 
            //KCV   = 7A662C B4B3605439  (TDES)
            //PIN KEY
            //CIPHER= D6AC6EFA4A482AB24B2F62A4E1236ECE     ***
            //CLEAR = DA01135410FAD3E1AB344A9FFF8125E6 
            //KCV   = C80AA2 88318628BC  (TDES) 


            LIB_EPP_KY3688H_SETPRT(0xA0, g_Prt1);//###

            byte[] kcv = new byte[5];
            
            //load master key
            byte[] keyVal = new byte[] { 0x95, 0xBA, 0xCC, 0x82, 0xBA, 0xD5, 0xA0, 0xC2, 0x1C, 0x70, 0x7D, 0xE7, 0x41, 0xA4, 0x4A, 0x3F };
            iST = LIB_EPP_KY3688H_LOADKEY(0, 0, 1, 2, keyVal, 16, kcv);
            if (iST < 0) { d_dpCode(iST); return; }

            //load pinkey
            byte[] pinkeyVal = new byte[] { 0xD6, 0xAC, 0x6E, 0xFA, 0x4A, 0x48, 0x2A, 0xB2, 0x4B, 0x2F, 0x62, 0xA4, 0xE1, 0x23, 0x6E, 0xCE };
            iST = LIB_EPP_KY3688H_LOADKEY(0, 1, 2, 2, pinkeyVal, 16, kcv);
            if (iST < 0) { d_dpCode(iST); return; }

            string str="";
            for (int i = 0; i < 3; i++) str += kcv[i].ToString("X2");
            t_pinblock.Text = str;

            d_dpStatus("Load keys suc.");
        }

        private void b_getpin_Click(object sender, EventArgs e)
        {
 /*           //string to byte[]
            //byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);
            //byte[] to string
            //string str = System.Text.Encoding.Default.GetString(byteArray);

            //string str = "A5FAFD33E9916245";
            string str = "91EE2875A5405912";
            byte[] byteArray = System.Text.Encoding.Default.GetBytes(str);
            byte[] code = new byte[8];
            LIB_EPP_KY3688H_ASCTOBCD(byteArray, code, 8);
            iST = LIB_EPP_KY3688H_ACTIVATE(code);
            if (iST < 0) { }//failed
            else { }//successful*/



            int MaxPinLen = 4;
            //pin enter
            //iST = LIB_EPP_KY3688H_GETPIN(4, MaxPinLen, 1, 60);//Auto to end.
            iST = LIB_EPP_KY3688H_GETPIN(4, MaxPinLen, 0, 60);//must to press the 'enter' and to end.
            if (iST < 0) { d_dpCode(iST); return; }

            //can create a thread to control
            //receive the enter status and control
            byte code = 0;
            byte[] codebuf = new byte[1];
            int EnterPinLen = 0;
            while (true)
            {
                if (LIB_EPP_KY3688H_READCODE(codebuf) != 0) continue;//no pin enter
                code = codebuf[0];
                if (code == 0x80) {
			        d_dpStatus(" Entry Timeout.");
			        break;
		        }
		        else if (code == 0x1B) {
			        d_dpStatus(" Entry Cancel.");
			        break;
		        }
		        else if (code == 0x0D) {
			        d_dpStatus(" Entry complete and confirmed.");
			        break;
		        }
		        else if (code == 0x08) {//clear
			        //user enter the FK 'clear', to clear the PIN that entered.
                    EnterPinLen = 0;
		        }
		        else if (code == 0x2A) {//'*'
                    //user enter the valid PIN
                    //if length of PIN < maxPinLen {TODO}
                    //if length of PIN = maxPinLen {TODO}
                    EnterPinLen++;
                    if (EnterPinLen >= MaxPinLen)
                    {
                        //Auto to end.
                        //d_dpStatus(" Entry complete and confirmed.");
                        //break;
                    }
		        }
            }//end while

            //gain pinblock and display
            string panstr = "123456789012";//pan
            byte[] panVal = System.Text.Encoding.Default.GetBytes(panstr);

			byte[] pinblock = new byte[9];
            iST = LIB_EPP_KY3688H_GETPINBLOCK(1, 2, 0, panVal, 12, pinblock);
			//if (iST < 0) { TODO :} 
            String str="";
            for (int i=0;i<8;i++) str += pinblock[i].ToString("X2");
            t_pinblock.Text = str;
            //enter pin=1234
            //pinblock =0C173D85E7D80ADD  (TDES, Ansi X9.8)
        }

        private void b_getdata_Click(object sender, EventArgs e)
        {
            LIB_EPP_KY3688H_SETPRT(0xA0, g_Prt1);//###

	        //start the Plain Text entry 
            iST = LIB_EPP_KY3688H_GETDATA();
            if (iST < 0) { d_dpCode(iST); return; }
            d_dpStatus(" please enter the data.");
            //can create a thread to control
            //receive the enter status and control
            byte code = 0;
            byte[] codebuf = new byte[1];
            string str = "";
            while (true)
            {
                if (LIB_EPP_KY3688H_READCODE(codebuf) != 0) continue;//no data enter
                code = codebuf[0];
                if (code == 0) continue;//no data enter
                if (code == 0x1B || code == 0x0D)
                {//complete enter
                    break;
                }
                str += code.ToString("X2");
                str += " ";
                t_data.Text = str;
            }//end while

            iST = LIB_EPP_KY3688H_CANCEL();
            if (iST < 0) { d_dpCode(iST); return; }
            d_dpStatus(" Entry data complete and confirmed.");
        }

        private void b_loadkeys2_Click(object sender, EventArgs e)
        {
           ROOT KEY = 1234567890ABCDEFFEDCBA0987654321
            Master KEY
            CLEAR = 95BACC82BAD5A0C21C707DE741A44A3F     *** 
            KCV   = 7A662C B4B3605439  (TDES)
            CIPHER = 407E1205C625168C1EFDFE1CB647BC12  (RootKey_Crypt(AES128)MasterKey)   AES!!!AES!!!AES!!!

            PIN KEY
            CIPHER= D6AC6EFA4A482AB24B2F62A4E1236ECE     ***
            CLEAR = DA01135410FAD3E1AB344A9FFF8125E6 
            KCV   = C80AA2 88318628BC  (TDES) 


            LIB_EPP_KY3688H_SETPRT(0xA0, 0x76);//###

            byte[] kcv = new byte[5];

            //load master key
            byte[] keyVal = new byte[] { 0x40, 0x7E, 0x12, 0x05, 0xC6, 0x25, 0x16, 0x8C, 0x1E, 0xFD, 0xFE, 0x1C, 0xB6, 0x47, 0xBC, 0x12 };
            iST = LIB_EPP_KY3688H_LOADKEY(0, 0, 1, 2, keyVal, 16, kcv);
            if (iST < 0) { d_dpCode(iST); return; }

            //load pinkey
            byte[] pinkeyVal = new byte[] { 0xD6, 0xAC, 0x6E, 0xFA, 0x4A, 0x48, 0x2A, 0xB2, 0x4B, 0x2F, 0x62, 0xA4, 0xE1, 0x23, 0x6E, 0xCE };
            iST = LIB_EPP_KY3688H_LOADKEY(0, 1, 2, 2, pinkeyVal, 16, kcv);
            if (iST < 0) { d_dpCode(iST); return; }

            string str = "";
            for (int i = 0; i < 3; i++) str += kcv[i].ToString("X2");
            t_pinblock.Text = str;

            d_dpStatus("Load keys suc.");
        }

        private void b_loadkeys3_Click(object sender, EventArgs e)
        {
            //Master KEY
            //CLEAR = 95BACC82BAD5A0C21C707DE741A44A3F     *** 
            //component #1= 11223344556677889900AABBCCDDEEFF
            //component #2= 8498FFC6EFB3D74A8570D75C8D79A4C0

            LIB_EPP_KY3688H_SETPRT(0xA0, 0x77);//###
            byte[] C1 = new byte[] { 0x11,0x22,0x33,0x44,0x55,0x66,0x77,0x88,0x99,0x00,0xAA,0xBB,0xCC,0xDD,0xEE,0xFF};
            byte[] C2 = new byte[] { 0x84,0x98,0xFF,0xC6,0xEF,0xB3,0xD7,0x4A,0x85,0x70,0xD7,0x5C,0x8D,0x79,0xA4,0xC0};
            byte[] kcv = new byte[5];

            iST = LIB_EPP_KY3688H_LOADKEY(0, 0, 1, 2, C1, 16, kcv);
            if (iST < 0) { d_dpCode(iST); return; }

            iST = LIB_EPP_KY3688H_LOADKEY(0, 1, 1, 2, C2, 16, kcv);
            if (iST < 0) { d_dpCode(iST); return; }

            iST = LIB_EPP_KY3688H_SETPRT(0xA1, 0x03);// (keyno0~keyno7)    0000 0011
            if (iST < 0) { d_dpCode(iST); return; }

            iST = LIB_EPP_KY3688H_SETPRT(0xA2, 0x00);// (keyno8~keyno15)   0000 0000
            if (iST < 0) { d_dpCode(iST); return; }

            iST = LIB_EPP_KY3688H_SETPRT(0xA3, 0x02);//store Keyno
            if (iST < 0) { d_dpCode(iST); return; }

            ///////////////////////
            //byte[] kcvdat = new byte[6];//3+3 usage+algorithm+length+kcv
            //LIB_EPP_KY3688H_GET_KCV(0x02, kcvdat);
            //string str1 = "";
            //for (int i = 0; i < 6; i++) str1 += kcvdat[i].ToString("X2");
            //t_data.Text = str1;
            //return;


            //PIN KEY
            //CIPHER= D6AC6EFA4A482AB24B2F62A4E1236ECE     ***
            //CLEAR = DA01135410FAD3E1AB344A9FFF8125E6 
            //KCV   = C80AA2 88318628BC  (TDES) 


            //load pinkey
            byte[] pinkeyVal = new byte[] { 0xD6, 0xAC, 0x6E, 0xFA, 0x4A, 0x48, 0x2A, 0xB2, 0x4B, 0x2F, 0x62, 0xA4, 0xE1, 0x23, 0x6E, 0xCE };
            iST = LIB_EPP_KY3688H_LOADKEY(2, 3, 2, 2, pinkeyVal, 16, kcv);
            if (iST < 0) { d_dpCode(iST); return; }

            string str = "";
            for (int i = 0; i < 3; i++) str += kcv[i].ToString("X2");
            t_pinblock.Text = str;

            d_dpStatus("Load keys suc.");
        }
    }
}
