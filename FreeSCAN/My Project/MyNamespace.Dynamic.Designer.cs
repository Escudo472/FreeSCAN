using System;
using System.ComponentModel;
using System.Diagnostics;

namespace FreeSCAN.My
{
	internal static partial class MyProject
	{
		internal partial class MyForms
		{

			[EditorBrowsable(EditorBrowsableState.Never)]
			public Form1 m_Form1;

			public Form1 Form1
			{
				[DebuggerHidden]
				get
				{
					m_Form1 = Create__Instance__(m_Form1);
					return m_Form1;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_Form1))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_Form1);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public FreqJump m_FreqJump;

			public FreqJump FreqJump
			{
				[DebuggerHidden]
				get
				{
					m_FreqJump = Create__Instance__(m_FreqJump);
					return m_FreqJump;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_FreqJump))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_FreqJump);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmAbout m_frmAbout;

			public frmAbout frmAbout
			{
				[DebuggerHidden]
				get
				{
					m_frmAbout = Create__Instance__(m_frmAbout);
					return m_frmAbout;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmAbout))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmAbout);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmBandPlan m_frmBandPlan;

			public frmBandPlan frmBandPlan
			{
				[DebuggerHidden]
				get
				{
					m_frmBandPlan = Create__Instance__(m_frmBandPlan);
					return m_frmBandPlan;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmBandPlan))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmBandPlan);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmCommsDownload m_frmCommsDownload;

			public frmCommsDownload frmCommsDownload
			{
				[DebuggerHidden]
				get
				{
					m_frmCommsDownload = Create__Instance__(m_frmCommsDownload);
					return m_frmCommsDownload;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmCommsDownload))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmCommsDownload);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmCOMPort m_frmCOMPort;

			public frmCOMPort frmCOMPort
			{
				[DebuggerHidden]
				get
				{
					m_frmCOMPort = Create__Instance__(m_frmCOMPort);
					return m_frmCOMPort;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmCOMPort))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmCOMPort);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmConsole m_frmConsole;

			public frmConsole frmConsole
			{
				[DebuggerHidden]
				get
				{
					m_frmConsole = Create__Instance__(m_frmConsole);
					return m_frmConsole;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmConsole))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmConsole);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmCtlIpod m_frmCtlIpod;

			public frmCtlIpod frmCtlIpod
			{
				[DebuggerHidden]
				get
				{
					m_frmCtlIpod = Create__Instance__(m_frmCtlIpod);
					return m_frmCtlIpod;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmCtlIpod))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmCtlIpod);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmCtlLCARS m_frmCtlLCARS;

			public frmCtlLCARS frmCtlLCARS
			{
				[DebuggerHidden]
				get
				{
					m_frmCtlLCARS = Create__Instance__(m_frmCtlLCARS);
					return m_frmCtlLCARS;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmCtlLCARS))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmCtlLCARS);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmCtlMini m_frmCtlMini;

			public frmCtlMini frmCtlMini
			{
				[DebuggerHidden]
				get
				{
					m_frmCtlMini = Create__Instance__(m_frmCtlMini);
					return m_frmCtlMini;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmCtlMini))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmCtlMini);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmCtlSetup m_frmCtlSetup;

			public frmCtlSetup frmCtlSetup
			{
				[DebuggerHidden]
				get
				{
					m_frmCtlSetup = Create__Instance__(m_frmCtlSetup);
					return m_frmCtlSetup;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmCtlSetup))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmCtlSetup);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmCtlWin m_frmCtlWin;

			public frmCtlWin frmCtlWin
			{
				[DebuggerHidden]
				get
				{
					m_frmCtlWin = Create__Instance__(m_frmCtlWin);
					return m_frmCtlWin;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmCtlWin))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmCtlWin);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmDupeN_N m_frmDupeN_N;

			public frmDupeN_N frmDupeN_N
			{
				[DebuggerHidden]
				get
				{
					m_frmDupeN_N = Create__Instance__(m_frmDupeN_N);
					return m_frmDupeN_N;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmDupeN_N))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmDupeN_N);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmFav m_frmFav;

			public frmFav frmFav
			{
				[DebuggerHidden]
				get
				{
					m_frmFav = Create__Instance__(m_frmFav);
					return m_frmFav;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmFav))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmFav);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmFill m_frmFill;

			public frmFill frmFill
			{
				[DebuggerHidden]
				get
				{
					m_frmFill = Create__Instance__(m_frmFill);
					return m_frmFill;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmFill))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmFill);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmFind m_frmFind;

			public frmFind frmFind
			{
				[DebuggerHidden]
				get
				{
					m_frmFind = Create__Instance__(m_frmFind);
					return m_frmFind;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmFind))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmFind);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmFSSetup m_frmFSSetup;

			public frmFSSetup frmFSSetup
			{
				[DebuggerHidden]
				get
				{
					m_frmFSSetup = Create__Instance__(m_frmFSSetup);
					return m_frmFSSetup;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmFSSetup))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmFSSetup);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmGPS m_frmGPS;

			public frmGPS frmGPS
			{
				[DebuggerHidden]
				get
				{
					m_frmGPS = Create__Instance__(m_frmGPS);
					return m_frmGPS;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmGPS))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmGPS);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmGPSSummary m_frmGPSSummary;

			public frmGPSSummary frmGPSSummary
			{
				[DebuggerHidden]
				get
				{
					m_frmGPSSummary = Create__Instance__(m_frmGPSSummary);
					return m_frmGPSSummary;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmGPSSummary))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmGPSSummary);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmImport m_frmImport;

			public frmImport frmImport
			{
				[DebuggerHidden]
				get
				{
					m_frmImport = Create__Instance__(m_frmImport);
					return m_frmImport;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmImport))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmImport);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmJust m_frmJust;

			public frmJust frmJust
			{
				[DebuggerHidden]
				get
				{
					m_frmJust = Create__Instance__(m_frmJust);
					return m_frmJust;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmJust))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmJust);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmLockout m_frmLockout;

			public frmLockout frmLockout
			{
				[DebuggerHidden]
				get
				{
					m_frmLockout = Create__Instance__(m_frmLockout);
					return m_frmLockout;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmLockout))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmLockout);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmLog m_frmLog;

			public frmLog frmLog
			{
				[DebuggerHidden]
				get
				{
					m_frmLog = Create__Instance__(m_frmLog);
					return m_frmLog;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmLog))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmLog);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmNewSite m_frmNewSite;

			public frmNewSite frmNewSite
			{
				[DebuggerHidden]
				get
				{
					m_frmNewSite = Create__Instance__(m_frmNewSite);
					return m_frmNewSite;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmNewSite))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmNewSite);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmOptimizer m_frmOptimizer;

			public frmOptimizer frmOptimizer
			{
				[DebuggerHidden]
				get
				{
					m_frmOptimizer = Create__Instance__(m_frmOptimizer);
					return m_frmOptimizer;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmOptimizer))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmOptimizer);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmParse m_frmParse;

			public frmParse frmParse
			{
				[DebuggerHidden]
				get
				{
					m_frmParse = Create__Instance__(m_frmParse);
					return m_frmParse;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmParse))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmParse);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmParseTGID m_frmParseTGID;

			public frmParseTGID frmParseTGID
			{
				[DebuggerHidden]
				get
				{
					m_frmParseTGID = Create__Instance__(m_frmParseTGID);
					return m_frmParseTGID;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmParseTGID))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmParseTGID);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmParseTrunk m_frmParseTrunk;

			public frmParseTrunk frmParseTrunk
			{
				[DebuggerHidden]
				get
				{
					m_frmParseTrunk = Create__Instance__(m_frmParseTrunk);
					return m_frmParseTrunk;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmParseTrunk))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmParseTrunk);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmPrintSetup m_frmPrintSetup;

			public frmPrintSetup frmPrintSetup
			{
				[DebuggerHidden]
				get
				{
					m_frmPrintSetup = Create__Instance__(m_frmPrintSetup);
					return m_frmPrintSetup;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmPrintSetup))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmPrintSetup);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmPrintWait m_frmPrintWait;

			public frmPrintWait frmPrintWait
			{
				[DebuggerHidden]
				get
				{
					m_frmPrintWait = Create__Instance__(m_frmPrintWait);
					return m_frmPrintWait;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmPrintWait))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmPrintWait);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmQKEdit m_frmQKEdit;

			public frmQKEdit frmQKEdit
			{
				[DebuggerHidden]
				get
				{
					m_frmQKEdit = Create__Instance__(m_frmQKEdit);
					return m_frmQKEdit;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmQKEdit))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmQKEdit);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmRadioPref246 m_frmRadioPref246;

			public frmRadioPref246 frmRadioPref246
			{
				[DebuggerHidden]
				get
				{
					m_frmRadioPref246 = Create__Instance__(m_frmRadioPref246);
					return m_frmRadioPref246;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmRadioPref246))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmRadioPref246);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmRecord m_frmRecord;

			public frmRecord frmRecord
			{
				[DebuggerHidden]
				get
				{
					m_frmRecord = Create__Instance__(m_frmRecord);
					return m_frmRecord;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmRecord))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmRecord);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmRRCon m_frmRRCon;

			public frmRRCon frmRRCon
			{
				[DebuggerHidden]
				get
				{
					m_frmRRCon = Create__Instance__(m_frmRRCon);
					return m_frmRRCon;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmRRCon))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmRRCon);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmRRTrn m_frmRRTrn;

			public frmRRTrn frmRRTrn
			{
				[DebuggerHidden]
				get
				{
					m_frmRRTrn = Create__Instance__(m_frmRRTrn);
					return m_frmRRTrn;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmRRTrn))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmRRTrn);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmSplash m_frmSplash;

			public frmSplash frmSplash
			{
				[DebuggerHidden]
				get
				{
					m_frmSplash = Create__Instance__(m_frmSplash);
					return m_frmSplash;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmSplash))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmSplash);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmStats m_frmStats;

			public frmStats frmStats
			{
				[DebuggerHidden]
				get
				{
					m_frmStats = Create__Instance__(m_frmStats);
					return m_frmStats;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmStats))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmStats);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmSysQK m_frmSysQK;

			public frmSysQK frmSysQK
			{
				[DebuggerHidden]
				get
				{
					m_frmSysQK = Create__Instance__(m_frmSysQK);
					return m_frmSysQK;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmSysQK))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmSysQK);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmViewInvalids m_frmViewInvalids;

			public frmViewInvalids frmViewInvalids
			{
				[DebuggerHidden]
				get
				{
					m_frmViewInvalids = Create__Instance__(m_frmViewInvalids);
					return m_frmViewInvalids;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmViewInvalids))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmViewInvalids);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public frmWaitXP m_frmWaitXP;

			public frmWaitXP frmWaitXP
			{
				[DebuggerHidden]
				get
				{
					m_frmWaitXP = Create__Instance__(m_frmWaitXP);
					return m_frmWaitXP;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_frmWaitXP))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_frmWaitXP);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public lblSiteNote m_lblSiteNote;

			public lblSiteNote lblSiteNote
			{
				[DebuggerHidden]
				get
				{
					m_lblSiteNote = Create__Instance__(m_lblSiteNote);
					return m_lblSiteNote;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_lblSiteNote))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_lblSiteNote);
				}
			}


			[EditorBrowsable(EditorBrowsableState.Never)]
			public networkserver m_networkserver;

			public networkserver networkserver
			{
				[DebuggerHidden]
				get
				{
					m_networkserver = Create__Instance__(m_networkserver);
					return m_networkserver;
				}
				[DebuggerHidden]
				set
				{
					if (ReferenceEquals(value, m_networkserver))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					Dispose__Instance__(ref m_networkserver);
				}
			}

		}

		internal partial class MyWebServices
		{

			[EditorBrowsable(EditorBrowsableState.Never)]
			public FreeSCAN.RRWsdl m_RRWsdl;

			public FreeSCAN.RRWsdl RRWsdl
			{
				[DebuggerHidden]
				get
				{
					m_RRWsdl = Create__Instance__<RRWsdl>(m_RRWsdl);
					return m_RRWsdl;
				}
				[DebuggerHidden]
				set
				{
					if (object.ReferenceEquals(value, m_RRWsdl))
						return;
					if (value is not null)
						throw new ArgumentException("Property can only be set to Nothing");
					this.Dispose__Instance__<RRWsdl>(ref m_RRWsdl);
				}
			}

		}
	}
}