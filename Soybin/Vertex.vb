Imports System.Windows.Media
Imports System.Windows.Media.Media3D
''' <summary>
''' 表示一个使用顶点描述的三角形粒子
''' </summary>
Public Class Vertex
    ''' <summary>
    ''' 获取或设置粒子寿命
    ''' </summary>
    ''' <returns></returns>
    Public Property Age As Integer
    ''' <summary>
    ''' 获取或设置三角形第一点坐标列表
    ''' </summary>
    Public Point1 As New List(Of Point3D)
    ''' <summary>
    ''' 获取或设置三角形第二点坐标列表
    ''' </summary>
    Public Point2 As New List(Of Point3D)
    ''' <summary>
    ''' 获取或设置三角形第三点坐标列表
    ''' </summary>
    Public Point3 As New List(Of Point3D)

    ''' <summary>
    ''' 获取或设置三角形第一点的亮度列表
    ''' </summary>
    Public Light1 As New List(Of Integer)
    ''' <summary>
    ''' 获取或设置三角形第二点的亮度列表
    ''' </summary>
    Public Light2 As New List(Of Integer)
    ''' <summary>
    ''' 获取或设置三角形第三点的亮度列表
    ''' </summary>
    Public Light3 As New List(Of Integer)

    ''' <summary>
    ''' 获取或设置三角形第一点的颜色列表
    ''' </summary>
    Public Color1 As New List(Of color)
    ''' <summary>
    ''' 获取或设置三角形第二点的颜色列表
    ''' </summary>
    Public Color2 As New List(Of Color)
    ''' <summary>
    ''' 获取或设置三角形第三点的颜色列表
    ''' </summary>
    Public Color3 As New List(Of Color)
    ''' <summary>
    ''' 获取或设置粒子行为函数
    ''' </summary>
    Public Act As Action
    ''' <summary>
    ''' 表示运算至第几游戏刻<br/>
    ''' 通常由Caculate方法自动完成。
    ''' </summary>
    Public Tick As Integer
    ''' <summary>
    ''' 获取或设置粒子的标签
    ''' </summary>
    Public Tag As String
    ''' <summary>
    ''' 将行为函数应用至坐标列表<br/>
    ''' 会在Export方法中自动调用，无需手动调用。
    ''' </summary>
    Public Overridable Sub Caculate()
        For Tick = 0 To Age
            If Not IsNothing(Act) Then
                Act()
            End If
        Next
        Act = Nothing
    End Sub

    ''' <summary>
    ''' 创建新的三角形粒子
    ''' </summary>
    ''' <param name="Life">粒子寿命</param>
    Public Sub New(Life As Integer)
        Age = Life

    End Sub
    ''' <summary>
    ''' 创建新的三角形粒子
    ''' </summary>
    ''' <param name="Life">粒子寿命</param>
    ''' <param name="point1">顶点1</param>
    ''' <param name="point2">顶点2</param>
    ''' <param name="point3">顶点3</param>
    Public Sub New(Life As Integer, point1 As Point3D, point2 As Point3D, point3 As Point3D)
        Age = Life
        Me.Point1.Add(point1)
        Me.Point2.Add(point2)
        Me.Point3.Add(point3)
    End Sub
    ''' <summary>
    ''' 将粒子输出为Minecraft命令
    ''' </summary>
    ''' <param name="precision">坐标保留至小数点后几位</param>
    ''' <returns></returns>
    Public Function Export(Optional precision As Integer = 4) As String
        Caculate()
        Dim command As String = "particle soy:vertex{age:" + CStr(Age)
        Dim replication As Integer
        Dim sx, sy, sz As String

        If Point1.Count > 0 Then
            replication = Point1.GetReplication
            sx = ",p1x:["
            sy = ",p1y:["
            sz = ",p1z:["
            For i = 0 To replication
                sx += Point1(i).X.ToString("F" + CStr(precision))
                sy += Point1(i).Y.ToString("F" + CStr(precision))
                sz += Point1(i).Z.ToString("F" + CStr(precision))
                If i < replication Then
                    sx += ","
                    sy += ","
                    sz += ","
                End If
            Next
            sx += "]"
            sy += "]"
            sz += "]"
            command += sx + sy + sz
        End If

        If Point2.Count > 0 Then
            replication = Point2.GetReplication
            sx = ",p2x:["
            sy = ",p2y:["
            sz = ",p2z:["
            For i = 0 To replication
                sx += Point2(i).X.ToString("F" + CStr(precision))
                sy += Point2(i).Y.ToString("F" + CStr(precision))
                sz += Point2(i).Z.ToString("F" + CStr(precision))
                If i < replication Then
                    sx += ","
                    sy += ","
                    sz += ","
                End If
            Next
            sx += "]"
            sy += "]"
            sz += "]"
            command += sx + sy + sz
        End If

        If Point3.Count > 0 Then
            replication = Point3.GetReplication
            sx = ",p3x:["
            sy = ",p3y:["
            sz = ",p3z:["
            For i = 0 To replication
                sx += Point3(i).X.ToString("F" + CStr(precision))
                sy += Point3(i).Y.ToString("F" + CStr(precision))
                sz += Point3(i).Z.ToString("F" + CStr(precision))
                If i < replication Then
                    sx += ","
                    sy += ","
                    sz += ","
                End If
            Next
            sx += "]"
            sy += "]"
            sz += "]"
            command += sx + sy + sz
        End If

        If Light1.Count > 0 Then
            command += ",l1:["
            replication = Light1.GetReplication
            For i = 0 To replication
                command += CStr(Light1(i))
                If i < replication Then
                    command += ","
                End If
            Next
            command += "]"
        End If

        If Light2.Count > 0 Then
            command += ",l2:["
            replication = Light2.GetReplication
            For i = 0 To replication
                command += CStr(Light2(i))
                If i < replication Then
                    command += ","
                End If
            Next
            command += "]"
        End If

        If Light3.Count > 0 Then
            command += ",l3:["
            replication = Light3.GetReplication
            For i = 0 To replication
                command += CStr(Light3(i))
                If i < replication Then
                    command += ","
                End If
            Next
            command += "]"
        End If

        If Color1.Count > 0 Then
            command += ",c1:["
            replication = Color1.GetReplication
            For i = 0 To replication
                If Color1(i).A < 255 Then
                    command += CStr((CType(Color1(i).R, Integer) << 16) + (CType(Color1(i).G, Integer) << 8) + Color1(i).B + (CType(255 - Color1(i).A, Integer) << 24))
                Else
                    command += CStr((CType(Color1(i).R, Integer) << 16) + (CType(Color1(i).G, Integer) << 8) + Color1(i).B)
                End If
                If i < replication Then
                    command += ","
                End If
            Next
            command += "]"
        End If

        If Color2.Count > 0 Then
            command += ",c2:["
            replication = Color2.GetReplication
            For i = 0 To replication
                If Color2(i).A < 255 Then
                    command += CStr((CType(Color2(i).R, Integer) << 16) + (CType(Color2(i).G, Integer) << 8) + Color2(i).B + (CType(255 - Color2(i).A, Integer) << 24))
                Else
                    command += CStr((CType(Color2(i).R, Integer) << 16) + (CType(Color2(i).G, Integer) << 8) + Color2(i).B)
                End If
                If i < replication Then
                    command += ","
                End If
            Next
            command += "]"
        End If

        If Color3.Count > 0 Then
            command += ",c3:["
            replication = Color3.GetReplication
            For i = 0 To replication
                If Color3(i).A < 255 Then
                    command += CStr((CType(Color3(i).R, Integer) << 16) + (CType(Color3(i).G, Integer) << 8) + Color3(i).B + (CType(255 - Color3(i).A, Integer) << 24))
                Else
                    command += CStr((CType(Color3(i).R, Integer) << 16) + (CType(Color3(i).G, Integer) << 8) + Color3(i).B)
                End If
                If i < replication Then
                    command += ","
                End If
            Next
            command += "]"
        End If
        command += "} "
        If Point1.Count > 0 Then
            command += Point1(0).X.ToString("F" + CStr(precision)) + " " + Point1(0).Y.ToString("F" + CStr(precision)) + " " + Point1(0).Z.ToString("F" + CStr(precision))
        Else
            command += "0 0 0"
        End If
        command += " 0 0 0 0 0 force @a " + Tag
        Return command
    End Function
End Class
