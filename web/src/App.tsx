import AppRoutes from './routes/AppRoutes'
import Navbar from './components/Navbar'
import Footer from'./components/Footer'
import ErrorMessage from'./components/ErrorMessage'

export default function App() {
  return(
    <>
      <Navbar />
      <main>
         <AppRoutes />
      </main>
      <Footer />
      <ErrorMessage message="No se pudo cargar"/>
    </>
  )
}
