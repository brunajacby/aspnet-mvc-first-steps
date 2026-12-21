using Microsoft.AspNetCore.Mvc;

namespace SoftDevLSB03_P01_MVC_Bruna.Controllers
{
    public class OlaMundoController : Controller
    {
        // 01 Dados
        private static List<Models.ClasseCao> listaCaes = new List<Models.ClasseCao>();

        // Função que retorna a view Index.
        public IActionResult Index()
        {
            //// Declaração e inicialização de um objeto "cao" da classe "ClasseCao".
            //var cao = new Models.ClasseCao
            //{
            //    Nome = "Rex",
            //    Idade = 5
            //};

            //return View(cao);

            return View(listaCaes);
        }

        // Função que chama a View de Inserção de dados de um objeto "ClasseCao".
        public IActionResult Create()
        {
            // Declaração e inicialização de um objeto "cao" da classe "ClasseCao".
            var cao = new Models.ClasseCao();

            return View(cao);
        }

        // Função que recebe os dados do objeto "ClasseCao" enviado pelo formulário da View Create.
        [HttpPost]
        public IActionResult AdicionarCao(Models.ClasseCao cao)
        {
            // Adiciona o objeto com os dados a uma lista.
            listaCaes.Add(cao);

            // Chama a função Index do controlador.
            return RedirectToAction(nameof(Index));
        }

        // Função "OlaMundo()" que retorna uma string "Olá, mundo!".
        public string OlaMundo()
        {
            return "Olá, mundo aqui do controlador 'OlaMundo'!";
        }

        // Função que retorna a view Index.
        public IActionResult SegundaView()
        {
            return View();
        }

    }
}