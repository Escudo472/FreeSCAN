Option Strict Off
Option Explicit On

Imports System
Imports System.Collections
Imports System.Collections.Generic
Imports System.ComponentModel
Imports System.Drawing
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

' ============================================================================
' VB6CompatShim.vb — in-project replacement for Microsoft.VisualBasic.Compatibility.
'
' Microsoft.VisualBasic.Compatibility does not exist on .NET 5+ (net8), so this
' file re-implements, inside the project, the exact surface the app consumes.
' Note: with the project's RootNamespace=FreeSCAN, the namespace below becomes
' FreeSCAN.Microsoft.VisualBasic.Compatibility.VB6; the Designer's fully
' qualified `Microsoft.VisualBasic.Compatibility.VB6.XxxArray` references
' resolve to it via namespace-relative lookup, and the project Import item
' (FreeSCAN.Microsoft.VisualBasic.Compatibility) brings the child VB6
' namespace into scope so bare `VB6.FontChangeBold(...)` calls compile.
'
' Surface provided (matching the real assembly's behavior):
'   * Support — a VB *Module* (module-ness is what makes bare VB6.<member>
'     resolve; a Class fails with BC30456). Font helpers, twips helpers,
'     GetItemString.
'   * BaseControlArray + nine typed arrays: LabelArray,
'     RadioButtonArray, ToolStripMenuItemArray, ButtonArray,
'     PictureBoxArray, ComboBoxArray, CheckBoxArray, TextBoxArray,
'     GroupBoxArray.
'
' Semantics were extracted from IL of the Framework 4.8 GAC runtime copy of
' Microsoft.VisualBasic.Compatibility, so behavior matches the real assembly:
'   - SetIndex registers a control at an index (error 341 if index<0; error 5
'     if the public 2-arg SetIndex is called after EndInit; error 360 if the
'     index is occupied; re-registration removes the old entry first; controls
'     registered through the public path are flagged design-time; control events
'     are hooked and re-raised with sender=control; TypeDescriptor.Refresh).
'   - Load clones the lowest-index control (the Designer-registered template)
'     via Activator.CreateInstance + TypeDescriptor property copy (skipping
'     Index/TabIndex/MdiList/Shortcut; RadioButton clones get Checked=False),
'     parents Control clones through Parent.Controls.Add, and registers them
'     dynamic (unloadable). Errors: 341, 360, 5 (no template), 7 (clone null).
'   - Unload: errors 341 (index<0), 544 (unregistered), 394 (design-time
'     control can never be unloaded); removes from all tables; detaches from
'     parent; always attempts Dispose (errors swallowed). Like the real
'     assembly, ToolStripMenuItem clones are orphaned (ToolStripMenuItem has
'     no Parent property, so the real late-bound Parent/Controls/Add path
'     fails silently and the clone never reaches a dropdown); this shim
'     mirrors that structure exactly, so DrawFavMenu behaves as it does today.
'   - UBound/LBound throw error 9 (OutOfBounds_CArr_NoCtlsInArray) when empty;
'     Count never throws; GetIndex throws error 343 for unregistered controls.
'   - Support font helpers match the real FontChangeStyle/Name/Size/GdiCharSet
'     implementations (Font(Font,FontStyle) and
'     Font(String,Single,FontStyle,GraphicsUnit,Byte) constructors).
'   - Twips helpers: GetDeviceCaps(LOGPIXELSX=88 / LOGPIXELSY=90) -> 1440/dpi,
'     computed once.
'   - GetItemString late-binds Items(index).ToString(); errors -> "".
'
' Deliberately NOT replicated (dead for this app / cosmetic edge cases):
'   AxHost OcxState cloning, Form.AcceptButton/CancelButton fixup, ToolTip1
'   tooltip transfer, legacy System.Windows.Forms.MenuItem array support
'   (InsertNewMenuItem/RemoveMenuItem), ScaleMode, and the dozens of other
'   array classes the real assembly carries.
' ============================================================================

Namespace Microsoft.VisualBasic.Compatibility
    Namespace VB6

        ' ==========================================================================
        ' Support — MUST be a Module, not a Class: VB module members resolve at
        ' namespace scope, which is what makes the app's bare VB6.FontChangeBold(...)
        ' / VB6.PixelsToTwipsX(...) calls compile (verified empirically: a Class
        ' fails with BC30456, a Module resolves).
        ' ==========================================================================
        Public Module Support

            <DllImport("user32.dll")> _
            Private Function GetDC(hWnd As IntPtr) As IntPtr
            End Function

            <DllImport("user32.dll")> _
            Private Function ReleaseDC(hWnd As IntPtr, hdc As IntPtr) As Integer
            End Function

            <DllImport("gdi32.dll")> _
            Private Function GetDeviceCaps(hdc As IntPtr, index As Integer) As Integer
            End Function

            Private s_TwipsSetUp As Boolean = False
            Private s_TwipsPerPixelX As Double = 0
            Private s_TwipsPerPixelY As Double = 0

            Private Sub SetUpTwipsPerPixel()
                If s_TwipsSetUp Then Return
                Dim hdc As IntPtr = GetDC(IntPtr.Zero)
                Try
                    Dim dx As Integer = GetDeviceCaps(hdc, 88)   ' LOGPIXELSX
                    Dim dy As Integer = GetDeviceCaps(hdc, 90)   ' LOGPIXELSY
                    If dx > 0 Then s_TwipsPerPixelX = 1440.0 / dx
                    If dy > 0 Then s_TwipsPerPixelY = 1440.0 / dy
                    s_TwipsSetUp = True
                Finally
                    ReleaseDC(IntPtr.Zero, hdc)
                End Try
            End Sub

            Public ReadOnly Property TwipsPerPixelX As Double
                Get
                    SetUpTwipsPerPixel()
                    Return s_TwipsPerPixelX
                End Get
            End Property

            Public ReadOnly Property TwipsPerPixelY As Double
                Get
                    SetUpTwipsPerPixel()
                    Return s_TwipsPerPixelY
                End Get
            End Property

            Public Function PixelsToTwipsX(Pixels As Double) As Double
                SetUpTwipsPerPixel()
                Return Pixels * s_TwipsPerPixelX
            End Function

            Public Function PixelsToTwipsY(Pixels As Double) As Double
                SetUpTwipsPerPixel()
                Return Pixels * s_TwipsPerPixelY
            End Function

            Public Function TwipsToPixelsX(Twips As Double) As Double
                SetUpTwipsPerPixel()
                Return Twips / s_TwipsPerPixelX
            End Function

            Public Function TwipsToPixelsY(Twips As Double) As Double
                SetUpTwipsPerPixel()
                Return Twips / s_TwipsPerPixelY
            End Function

            ' --- Font helpers: semantics mirror the real Support implementation ---

            Public Function FontChangeBold(CurrentFont As Font, Bold As Boolean) As Font
                Return FontChangeStyle(CurrentFont, FontStyle.Bold, Bold)
            End Function

            Public Function FontChangeItalic(CurrentFont As Font, Italic As Boolean) As Font
                Return FontChangeStyle(CurrentFont, FontStyle.Italic, Italic)
            End Function

            Public Function FontChangeUnderline(CurrentFont As Font, Underline As Boolean) As Font
                Return FontChangeStyle(CurrentFont, FontStyle.Underline, Underline)
            End Function

            Public Function FontChangeStrikeout(CurrentFont As Font, Strikeout As Boolean) As Font
                Return FontChangeStyle(CurrentFont, FontStyle.Strikeout, Strikeout)
            End Function

            Private Function FontChangeStyle(CurrentFont As Font, StyleBit As FontStyle, NewValue As Boolean) As Font
                If ((CurrentFont.Style And StyleBit) > 0) = NewValue Then Return CurrentFont
                Dim newStyle As Integer = CInt(CurrentFont.Style) And Not CInt(StyleBit)
                If NewValue Then newStyle = newStyle Or CInt(StyleBit)
                Return New Font(CurrentFont, CType(newStyle, FontStyle))
            End Function

            Public Function FontChangeName(CurrentFont As Font, FontName As String) As Font
                If CurrentFont.Name = FontName Then Return CurrentFont
                Return New Font(FontName, CurrentFont.SizeInPoints, CurrentFont.Style, GraphicsUnit.Point, CurrentFont.GdiCharSet)
            End Function

            Public Function FontChangeSize(CurrentFont As Font, Size As Single) As Font
                If Math.Round(CurrentFont.SizeInPoints, 2) = Math.Round(Size, 2) Then Return CurrentFont
                Return New Font(CurrentFont.Name, Size, CurrentFont.Style, GraphicsUnit.Point, CurrentFont.GdiCharSet)
            End Function

            Public Function FontChangeGdiCharSet(CurrentFont As Font, GdiCharSet As Byte) As Font
                If CurrentFont.GdiCharSet = GdiCharSet Then Return CurrentFont
                Return New Font(CurrentFont.Name, CurrentFont.SizeInPoints, CurrentFont.Style, GraphicsUnit.Point, GdiCharSet)
            End Function

            ' --- GetItemString: late-bound Items(index).ToString(); errors -> "" ---

            Public Function GetItemString(control As Object, index As Integer) As String
                Try
                    If control Is Nothing Then Return ""
                    Dim pi As PropertyInfo = control.GetType().GetProperty("Items")
                    If pi Is Nothing Then Return ""
                    Dim col As Object = pi.GetValue(control, Nothing)
                    If col Is Nothing Then Return ""
                    Dim itemGetter As PropertyInfo = col.GetType().GetProperty("Item")
                    If itemGetter Is Nothing Then Return ""
                    Dim item As Object = itemGetter.GetValue(col, New Object() {CType(index, Integer)})
                    If item IsNot Nothing Then Return item.ToString()
                Catch
                End Try
                Return ""
            End Function

        End Module

        ' ==========================================================================
        ' BaseControlArray — storage/registration semantics mirroring the real
        ' BaseControlArray (three tables: indices ctl->index, controls index->ctl,
        ' design-time flags). Events are re-raised with sender=control so the
        ' app's GetIndex(eventSender) pattern works.
        ' ==========================================================================
        Public Class BaseControlArray
            Inherits Component
            Implements ISupportInitialize

            ' -- Event surface (union of what the app wires; inherited by all
            '    typed array classes. Extra events on types that lack the
            '    corresponding control event simply never fire.) --
            Public Event Click(sender As Object, e As EventArgs)
            Public Event DoubleClick(sender As Object, e As EventArgs)
            Public Event CheckedChanged(sender As Object, e As EventArgs)
            Public Event CheckStateChanged(sender As Object, e As EventArgs)
            Public Event SelectedIndexChanged(sender As Object, e As EventArgs)
            Public Event MouseUp(sender As Object, e As MouseEventArgs)
            Public Event MouseDown(sender As Object, e As MouseEventArgs)
            Public Event MouseMove(sender As Object, e As MouseEventArgs)
            Public Event MouseEnter(sender As Object, e As EventArgs)
            Public Event MouseLeave(sender As Object, e As EventArgs)
            Public Event MouseHover(sender As Object, e As EventArgs)

            Private indices As New Dictionary(Of Object, Integer)()     ' control -> index
            Private controls As New Dictionary(Of Integer, Object)()    ' index -> control
            Private designTime As New Dictionary(Of Object, Boolean)()  ' design-time registered controls
            Private fIsEndInitCalled As Boolean = False
            Private m_components As IContainer = Nothing

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                m_components = components
            End Sub

            ' -- Registration --

            Public Sub SetIndex(control As Object, index As Integer)
                BaseSetIndex(control, index, False)
            End Sub

            Public Function GetIndex(control As Object) As Integer
                If indices.ContainsKey(control) Then Return indices(control)
                Throw ArrErr(343, "ERR_CArrObjectNotArray")
            End Function

            Public Sub ResetIndex()
                ' No-op in the real assembly as well.
            End Sub

            Public Function ShouldSerializeIndex(control As Object) As Boolean
                Return indices.ContainsKey(control)
            End Function

            Public Function CanExtend(extendee As Object) As Boolean
                Return indices.ContainsKey(extendee)
            End Function

            ' -- Item access --

            Protected Function BaseGetItem(index As Integer) As Object
                If controls.ContainsKey(index) Then Return controls(index)
                Throw ArrErr(544, "ERR_CArrIllegalIndex1")
            End Function

            ' -- Count / bounds --

            Public ReadOnly Property Count As Integer
                Get
                    Return controls.Count
                End Get
            End Property

            Public Function UBound() As Integer
                If controls.Count = 0 Then Throw ArrErr(9, "OutOfBounds_CArr_NoCtlsInArray")
                Dim maxIdx As Integer = -1
                For Each kv As KeyValuePair(Of Integer, Object) In controls
                    If kv.Key > maxIdx Then maxIdx = kv.Key
                Next
                Return maxIdx
            End Function

            Public Function LBound() As Integer
                If controls.Count = 0 Then Throw ArrErr(9, "OutOfBounds_CArr_NoCtlsInArray")
                Dim minIdx As Integer = Integer.MaxValue
                For Each kv As KeyValuePair(Of Integer, Object) In controls
                    If kv.Key < minIdx Then minIdx = kv.Key
                Next
                Return minIdx
            End Function

            Public Function GetEnumerator() As IEnumerator
                Dim snapshot As New List(Of Object)(controls.Values)
                Return snapshot.GetEnumerator()
            End Function

            ' -- Load / Unload --

            Public Sub Load(index As Integer)
                If index < 0 Then Throw ArrErr(341, "ERR_CArrCantAlloc")
                If controls.ContainsKey(index) Then Throw ArrErr(360, "ERR_CArrObjectAlreadyLoaded1")
                Dim template As Object = GetLowestCtl()
                If template Is Nothing Then Throw ArrErr(5, "CArr_NoControlToClone")
                Dim clone As Object = CloneControl(template, index)
                If clone Is Nothing Then Throw ArrErr(7, "CArr_UnableToClone")
                BaseSetIndex(clone, index, True)
            End Sub

            Public Sub Unload(index As Integer)
                If index < 0 Then Throw ArrErr(341, "ERR_CArrCantAlloc")
                If Not controls.ContainsKey(index) Then Throw ArrErr(544, "ERR_CArrIllegalIndex1")
                Dim ctl As Object = controls(index)
                If designTime.ContainsKey(ctl) Then Throw ArrErr(394, "ERR_CArrLdStaticControl")
                controls.Remove(index)
                indices.Remove(ctl)
                designTime.Remove(ctl)
                ' Detach from parent. Real assembly: legacy MenuItem -> RemoveMenuItem,
                ' otherwise late-bound Parent.Controls.Remove (catch -> components.Remove);
                ' errors swallowed.
                Try
                    If TypeOf ctl Is Control Then
                        Dim c As Control = DirectCast(ctl, Control)
                        If c.Parent IsNot Nothing Then c.Parent.Controls.Remove(c)
                    End If
                Catch
                    Try
                        If TypeOf ctl Is IComponent AndAlso m_components IsNot Nothing Then
                            m_components.Remove(DirectCast(ctl, IComponent))
                        End If
                    Catch
                    End Try
                End Try
                ' Always attempt Dispose (real: late-bound "Dispose", errors swallowed).
                Try
                    If TypeOf ctl Is IDisposable Then DirectCast(ctl, IDisposable).Dispose()
                Catch
                End Try
            End Sub

            ' -- ISupportInitialize --

            Public Sub BeginInit() Implements ISupportInitialize.BeginInit
            End Sub

            Public Sub EndInit() Implements ISupportInitialize.EndInit
                fIsEndInitCalled = True
            End Sub

            ' -- Protected surface used by the typed derived classes --

            Protected Sub BaseSetIndex(control As Object, index As Integer, fIsDynamic As Boolean)
                If index < 0 Then Throw ArrErr(341, "ERR_CArrCantAlloc")
                If Not CanCallSetIndex(fIsDynamic) Then Throw ArrErr(5, "ERR_IllegalFuncCall")
                If controls.ContainsKey(index) Then Throw ArrErr(360, "ERR_CArrObjectAlreadyLoaded1")
                If indices.ContainsKey(control) Then
                    ' Re-registration: drop the old entry first, then re-register.
                    controls.Remove(indices(control))
                End If
                indices(control) = index
                controls(index) = control
                If Not fIsDynamic Then designTime(control) = True
                HookUpControlEvents(control)
                TypeDescriptor.Refresh(control)
            End Sub

            Private Function CanCallSetIndex(fIsDynamic As Boolean) As Boolean
                Return Not ((Not fIsDynamic) AndAlso fIsEndInitCalled)
            End Function

            Protected Function GetLowestCtl() As Object
                Try
                    Return controls(LBound())
                Catch
                    Return Nothing
                End Try
            End Function

            Protected Overridable Sub HookUpControlEvents(control As Object)
                If TypeOf control Is Control Then
                    Dim c As Control = DirectCast(control, Control)
                    AddHandler c.Click, AddressOf FireClick
                    AddHandler c.DoubleClick, AddressOf FireDoubleClick
                    AddHandler c.MouseUp, AddressOf FireMouseUp
                    AddHandler c.MouseDown, AddressOf FireMouseDown
                    AddHandler c.MouseMove, AddressOf FireMouseMove
                    AddHandler c.MouseEnter, AddressOf FireMouseEnter
                    AddHandler c.MouseLeave, AddressOf FireMouseLeave
                    AddHandler c.MouseHover, AddressOf FireMouseHover
                    If TypeOf control Is RadioButton Then
                        AddHandler DirectCast(control, RadioButton).CheckedChanged, AddressOf FireCheckedChanged
                    ElseIf TypeOf control Is CheckBox Then
                        AddHandler DirectCast(control, CheckBox).CheckedChanged, AddressOf FireCheckedChanged
                        AddHandler DirectCast(control, CheckBox).CheckStateChanged, AddressOf FireCheckStateChanged
                    ElseIf TypeOf control Is ComboBox Then
                        AddHandler DirectCast(control, ComboBox).SelectedIndexChanged, AddressOf FireSelectedIndexChanged
                    End If
                ElseIf TypeOf control Is ToolStripMenuItem Then
                    Dim t As ToolStripMenuItem = DirectCast(control, ToolStripMenuItem)
                    AddHandler t.Click, AddressOf FireClick
                    AddHandler t.DoubleClick, AddressOf FireDoubleClick
                    AddHandler t.CheckedChanged, AddressOf FireCheckedChanged
                    AddHandler t.CheckStateChanged, AddressOf FireCheckStateChanged
                    AddHandler t.MouseUp, AddressOf FireMouseUp
                    AddHandler t.MouseDown, AddressOf FireMouseDown
                    AddHandler t.MouseMove, AddressOf FireMouseMove
                    AddHandler t.MouseEnter, AddressOf FireMouseEnter
                    AddHandler t.MouseLeave, AddressOf FireMouseLeave
                    AddHandler t.MouseHover, AddressOf FireMouseHover
                End If
            End Sub

            Protected Function CloneControl(template As Object, index As Integer) As Object
                If template Is Nothing Then Return Nothing
                Dim clone As Object = Activator.CreateInstance(template.GetType())
                If clone Is Nothing Then Return Nothing
                ' Property copy via TypeDescriptor (real assembly skips Index,
                ' TabIndex, MdiList, Shortcut and forces Checked=False on
                ' RadioButton clones; per-property errors are swallowed there via
                ' Err.Clear — mirrored here with per-property Try/Catch).
                Try
                    Dim props As PropertyDescriptorCollection = TypeDescriptor.GetProperties(template)
                    For Each pd As PropertyDescriptor In props
                        Dim nm As String = pd.Name
                        If nm = "Index" OrElse nm = "TabIndex" OrElse nm = "MdiList" OrElse nm = "Shortcut" Then Continue For
                        If nm = "Checked" AndAlso TypeOf clone Is RadioButton Then
                            Try
                                DirectCast(clone, RadioButton).Checked = False
                            Catch
                            End Try
                        Else
                            Try
                                pd.SetValue(clone, pd.GetValue(template))
                            Catch
                            End Try
                        End If
                    Next
                Catch
                End Try
                ' Parenting — mirrors the real structure: Controls get
               ' Parent.Controls.Add; anything else falls back to the container.
                ' ToolStripMenuItem clones end up orphaned here exactly as they
                ' do with the real assembly (no Parent property => the late-bound
                ' path fails => the clone is never dropped into a dropdown).
                Try
                    If TypeOf clone Is Control Then
                        Dim c As Control = DirectCast(clone, Control)
                        If c.Parent IsNot Nothing Then c.Parent.Controls.Add(c)
                    End If
                Catch
                    Try
                        If TypeOf clone Is IComponent AndAlso m_components IsNot Nothing Then
                            m_components.Add(DirectCast(clone, IComponent))
                        End If
                    Catch
                    End Try
                End Try
                Return clone
            End Function

            ' -- Event re-raise plumbing (sender = the contained control) --

            Private Sub FireClick(sender As Object, e As EventArgs)
                RaiseEvent Click(sender, e)
            End Sub

            Private Sub FireDoubleClick(sender As Object, e As EventArgs)
                RaiseEvent DoubleClick(sender, e)
            End Sub

            Private Sub FireCheckedChanged(sender As Object, e As EventArgs)
                RaiseEvent CheckedChanged(sender, e)
            End Sub

            Private Sub FireCheckStateChanged(sender As Object, e As EventArgs)
                RaiseEvent CheckStateChanged(sender, e)
            End Sub

            Private Sub FireSelectedIndexChanged(sender As Object, e As EventArgs)
                RaiseEvent SelectedIndexChanged(sender, e)
            End Sub

            Private Sub FireMouseUp(sender As Object, e As MouseEventArgs)
                RaiseEvent MouseUp(sender, e)
            End Sub

            Private Sub FireMouseDown(sender As Object, e As MouseEventArgs)
                RaiseEvent MouseDown(sender, e)
            End Sub

            Private Sub FireMouseMove(sender As Object, e As MouseEventArgs)
                RaiseEvent MouseMove(sender, e)
            End Sub

            Private Sub FireMouseEnter(sender As Object, e As EventArgs)
                RaiseEvent MouseEnter(sender, e)
            End Sub

            Private Sub FireMouseLeave(sender As Object, e As EventArgs)
                RaiseEvent MouseLeave(sender, e)
            End Sub

            Private Sub FireMouseHover(sender As Object, e As EventArgs)
                RaiseEvent MouseHover(sender, e)
            End Sub

            Private Function ArrErr(num As Integer, name As String) As Exception
                Return New Exception("Microsoft.VisualBasic.Compatibility.VB6: error " & num.ToString() & " (" & name & ")")
            End Function

        End Class

        ' ==========================================================================
        ' Typed control-array classes. Each mirrors the real one: parameterless
        ' and IContainer constructors plus a typed default Item property.
        ' ==========================================================================

        Public Class LabelArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As Label
                Get
                    Return DirectCast(BaseGetItem(index), Label)
                End Get
            End Property
        End Class

        Public Class RadioButtonArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As RadioButton
                Get
                    Return DirectCast(BaseGetItem(index), RadioButton)
                End Get
            End Property
        End Class

        Public Class ToolStripMenuItemArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As ToolStripMenuItem
                Get
                    Return DirectCast(BaseGetItem(index), ToolStripMenuItem)
                End Get
            End Property
        End Class

        Public Class ButtonArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As Button
                Get
                    Return DirectCast(BaseGetItem(index), Button)
                End Get
            End Property
        End Class

        Public Class PictureBoxArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As PictureBox
                Get
                    Return DirectCast(BaseGetItem(index), PictureBox)
                End Get
            End Property
        End Class

        Public Class ComboBoxArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As ComboBox
                Get
                    Return DirectCast(BaseGetItem(index), ComboBox)
                End Get
            End Property
        End Class

        Public Class CheckBoxArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As CheckBox
                Get
                    Return DirectCast(BaseGetItem(index), CheckBox)
                End Get
            End Property
        End Class

        Public Class TextBoxArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As TextBox
                Get
                    Return DirectCast(BaseGetItem(index), TextBox)
                End Get
            End Property
        End Class

        Public Class GroupBoxArray
            Inherits BaseControlArray

            Public Sub New()
            End Sub

            Public Sub New(components As IContainer)
                MyBase.New(components)
            End Sub

            Public Default ReadOnly Property Item(index As Integer) As GroupBox
                Get
                    Return DirectCast(BaseGetItem(index), GroupBox)
                End Get
            End Property
        End Class

    End Namespace
End Namespace