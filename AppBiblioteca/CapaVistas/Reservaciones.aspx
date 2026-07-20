<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reservaciones.aspx.cs" Inherits="AppBiblioteca.CapaVistas.Reservaciones" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
     <link rel="stylesheet" type="text/css" href="~/css/Estilo.css" />
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
                <div>
            <ul>
    <li><a class="active" href="/CapaVistas/Default.aspx">Home</a></li>
    <li><a href="/CapaVistas/Libros.aspx">Libros</a></li>
    <li><a href="/CapaVistas/Usuarios.aspx">Usuarios</a></li>
    <li><a href="/CapaVistas/Reservaciones.aspx">Reservaciones</a></li>
</ul>
        </div>
        <div>
            <h1>Reservaciones</h1>
        </div>
        <div>
            <asp:GridView ID="GridView1" runat="server"></asp:GridView>
            <br />
        </div>

        <div>
            <asp:Label ID="lidlibro" runat="server" Text="Id Libro"></asp:Label>
            <br />
            <asp:TextBox ID="txtidlibro" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="lcedula" runat="server" Text="Cedula Usuario"></asp:Label>
            <br />
            <asp:TextBox ID="txtcedula" runat="server"></asp:TextBox>
            <br />
            <asp:Label ID="lfecha" runat="server" Text="Fecha Reserva (aaaa-mm-dd)"></asp:Label>
            <br />
            <asp:TextBox ID="txtfecha" runat="server"></asp:TextBox>
            <br />
        </div>
        <div>
            <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
            <asp:Button ID="btnActualizar" runat="server" Text="Actualizar" OnClick="btnActualizar_Click" />
            <asp:Button ID="btnEliminar" runat="server" Text="Eliminar" OnClick="btnEliminar_Click" />
            <asp:Button ID="btnConsultar" runat="server" Text="Consultar" OnClick="btnConsultar_Click" />
        </div>
        <div>
            <br />
            <asp:Label ID="lmensaje" runat="server" Text="" ForeColor="Red"></asp:Label>
        </div>
    </form>
</body>
</html>
