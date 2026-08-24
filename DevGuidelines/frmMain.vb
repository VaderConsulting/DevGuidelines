#Region " Imports "

Imports System
Imports System.Text

#End Region

''' <summary>
''' 
''' </summary>
''' <remarks></remarks>
Public Class frmMain

#Region " Constants "

    Dim SUCCESS As Int32 = 0

#End Region

#Region " Constructors "

    Public Sub New()

        ' This call is required by the Windows Form Designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub

#End Region

#Region " Private variables "

    Private m_Username As String

#End Region

#Region " Properties "

    ''' <summary>
    ''' The current Username
    ''' </summary>
    ''' <value>The Username to set</value>
    ''' <returns>The Username in use</returns>
    ''' <remarks>V1.0 D. Robinson</remarks>
    Public Property Username() As String
        Get
            Return m_Username
        End Get
        Set(ByVal value As String)
            m_Username = value
        End Set
    End Property

#End Region

#Region " Methods "

    ''' <summary>
    ''' Perform small task, not requiring a result code
    ''' </summary>
    ''' <param name="FirstParameter">The first parameter</param>
    ''' <param name="SecondParameter">The second parameter</param>
    ''' <remarks>V1.0 D. Robinson</remarks>
    Public Sub DoSomething(ByVal FirstParameter As String, ByVal SecondParameter As Int32)
        ' Not a lot happens here
    End Sub

    ''' <summary>
    ''' Returns a result
    ''' </summary>
    ''' <param name="InboundParameter">The first parameter</param>
    ''' <param name="OutboundParameter">The second parameter</param>
    ''' <returns>CADS_ERRORCODE</returns>
    ''' <remarks>V1.0 D. Robinson</remarks>
    Public Function ReturnResult(ByVal InboundParameter As String, ByRef OutboundParameter As Int32) As Int32
        Dim ReturnValue As Int32

        ' Do something

        Try
            Return SUCCESS
        Catch ex As Exception
            Return ReturnValue
        End Try

    End Function

    ''' <summary>
    ''' An incorrect development style
    ''' </summary>
    ''' <param name="strName">Hungarian notation of a String variable name</param>
    ''' <param name="intNumber">Hungarian notation of an Integer variable name</param>
    ''' <remarks>V1.0 D. Robinson</remarks>
    Public Sub IncorrectStyle(ByVal strName As String, ByVal intNumber As Int32)
        Dim intAnInteger As Int32
        Dim strAString As String

        strAString = intAnInteger.ToString

    End Sub

    ''' <summary>
    ''' This is the correct way to format your Methods
    ''' </summary>
    ''' <param name="Name">The name</param>
    ''' <param name="Number">The number</param>
    ''' <remarks>V1.0 D. Robinson</remarks>
    Private Sub CorrectStyle(ByVal Name As String, ByVal Number As Int32)
        Dim NumberToConvert As Integer
        Dim ConvertedNumber As String

        ConvertedNumber = NumberToConvert.ToString

    End Sub

#End Region

End Class
